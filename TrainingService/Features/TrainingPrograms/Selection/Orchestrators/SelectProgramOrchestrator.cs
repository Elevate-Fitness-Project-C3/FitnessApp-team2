using MediatR;
using TrainingService.Features.TrainingPrograms.Recommendations.Services;
using TrainingService.Features.TrainingPrograms.Selection.Commands;
using TrainingService.Features.TrainingPrograms.Selection.DTOs;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;
using TrainingService.Features.TrainingPrograms.Selection.Queries;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.TrainingPrograms.Selection.Orchestrators;

public sealed class SelectProgramOrchestrator
{
    private readonly IFitnessProfileClient _fitnessProfileClient;
    private readonly IPremiumEntitlementService _entitlementService;
    private readonly IActiveWorkoutSessionChecker _activeSessionChecker;
    private readonly IMediator _mediator;

    public SelectProgramOrchestrator(
        IFitnessProfileClient fitnessProfileClient,
        IPremiumEntitlementService entitlementService,
        IActiveWorkoutSessionChecker activeSessionChecker,
        IMediator mediator)
    {
        _fitnessProfileClient = fitnessProfileClient;
        _entitlementService = entitlementService;
        _activeSessionChecker = activeSessionChecker;
        _mediator = mediator;
    }

    public async Task<ProgramSelectionPreviewDto> PreviewAsync(
        Guid userId,
        int programId,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate onboarding completeness via live Sync HTTP profile read
        var preferences = await _fitnessProfileClient.GetAuthorizedUserPreferencesAsync(cancellationToken);
        ProgramRecommendationEngine.ValidateOnboarding(preferences);

        // 2. Load program metadata
        var program = await _mediator.Send(new GetProgramForSelectionQuery(programId), cancellationToken);
        if (program is null)
        {
            throw new KeyNotFoundException($"Training program with ID {programId} was not found.");
        }

        // 3. Evaluate compatibility warnings
        var compatibility = ProgramRecommendationEngine.EvaluateCompatibility(
            program.Goal,
            program.Level,
            program.DaysPerWeek,
            preferences);

        // 4. Evaluate hard eligibility gates without blocking preview
        var alreadyActive = await _mediator.Send(new GetProgramAttemptForSelectionQuery(userId, programId), cancellationToken) is not null;
        var blockingReason = alreadyActive ? null : await GetHardBlockingReasonAsync(userId, program, cancellationToken);

        return new ProgramSelectionPreviewDto
        {
            ProgramId = program.Id,
            Title = program.Title,
            Goal = program.Goal,
            Level = program.Level,
            DurationWeeks = program.DurationWeeks,
            DaysPerWeek = program.DaysPerWeek,
            AccessTier = program.AccessTier.ToString(),
            Status = program.Status.ToString(),
            IsCompatible = compatibility.IsCompatible,
            RequiresWarningConfirmation = !alreadyActive && !compatibility.IsCompatible,
            CompatibilityWarnings = compatibility.Concerns.ToList(),
            IsEligible = blockingReason is null,
            BlockingReason = blockingReason
        };
    }

    public async Task<ProgramSelectionResultDto> SelectAsync(
        Guid userId,
        int programId,
        bool confirmWarnings,
        CancellationToken cancellationToken = default)
    {
        // Return the existing active attempt before re-evaluating eligibility for a new attempt.
        var existing = await _mediator.Send(new GetProgramAttemptForSelectionQuery(userId, programId), cancellationToken);
        if (existing is not null)
            return ToResult(existing, [], "This training program is already your active program.");

        // 1. Re-check onboarding completeness at commit time
        var preferences = await _fitnessProfileClient.GetAuthorizedUserPreferencesAsync(cancellationToken);
        ProgramRecommendationEngine.ValidateOnboarding(preferences);

        // 2. Re-check program existence and Published status
        var program = await _mediator.Send(new GetProgramForSelectionQuery(programId), cancellationToken);
        if (program is null)
        {
            throw new KeyNotFoundException($"Training program with ID {programId} was not found.");
        }

        if (program.Status != ProgramStatus.Published)
        {
            throw new ProgramNotEligibleException(
                StatusCodes.Status409Conflict,
                "Program Not Published",
                $"Training program '{program.Title}' cannot be selected because its status is '{program.Status}'.");
        }

        // 3. Re-check Premium entitlement (Core-only MVP blocks Premium activation)
        var hasEntitlement = await _entitlementService.HasActiveEntitlementAsync(
            userId,
            program.AccessTier,
            cancellationToken);

        if (!hasEntitlement)
        {
            throw new ProgramNotEligibleException(
                StatusCodes.Status403Forbidden,
                "Premium Entitlement Required",
                "Premium training programs may be viewed but cannot be activated without a valid active subscription entitlement.");
        }

        // The activation command checks workout state under the lifecycle lock.
        // 5. Re-evaluate compatibility warnings at commit time
        var compatibility = ProgramRecommendationEngine.EvaluateCompatibility(
            program.Goal,
            program.Level,
            program.DaysPerWeek,
            preferences);

        if (!compatibility.IsCompatible && !confirmWarnings)
        {
            throw new WarningConfirmationRequiredException(compatibility.Concerns);
        }

        // 6. Persist program selection atomically
        var attemptId = await _mediator.Send(
            new ActivateUserProgramCommand(userId, programId, WarningsConfirmed: !compatibility.IsCompatible && confirmWarnings),
            cancellationToken);

        var activated = await _mediator.Send(
            new GetProgramAttemptForSelectionQuery(userId, programId, attemptId), cancellationToken)
            ?? throw new InvalidOperationException("The selected program attempt could not be loaded.");

        return ToResult(activated, compatibility.Concerns.ToList(), "Training program selection processed successfully.");
    }

    private static ProgramSelectionResultDto ToResult(
        ProgramAttemptForSelectionDto attempt, List<string> warnings, string message) => new()
    {
        AttemptId = attempt.AttemptId,
        ProgramId = attempt.ProgramId,
        Title = attempt.Title,
        Status = attempt.Status.ToString(),
        WarningsConfirmed = attempt.WarningsConfirmed,
        AppliedWarnings = warnings,
        StartedAtUtc = attempt.StartedAtUtc,
        Message = message
    };

    private async Task<string?> GetHardBlockingReasonAsync(
        Guid userId,
        ProgramSelectionCandidateDto program,
        CancellationToken cancellationToken)
    {
        if (program.Status != ProgramStatus.Published)
        {
            return $"Program status is '{program.Status}'. Only Published programs can be selected.";
        }

        var hasEntitlement = await _entitlementService.HasActiveEntitlementAsync(
            userId,
            program.AccessTier,
            cancellationToken);

        if (!hasEntitlement)
        {
            return "Premium training programs cannot be activated without an active subscription entitlement.";
        }

        if (await _activeSessionChecker.HasInProgressSessionAsync(userId, cancellationToken))
        {
            return "Cannot switch programs while a workout session is InProgress.";
        }

        return null;
    }
}
