using MediatR;
using TrainingService.Features.GetActiveUserProgram.Get;
using TrainingService.Features.TrainingPrograms.Get;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public sealed class ManageUserTrainingProgramOrchestrator
{
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;

    public ManageUserTrainingProgramOrchestrator(
        ISender sender,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;
        _unitOfWork = unitOfWork;
    }

    public async Task<ManageUserTrainingProgramDTO> SelectAsync(
        Guid userId,
        int programId,
        CancellationToken cancellationToken)
    {
        await EnsurePublishedProgram(programId, cancellationToken);

        var activeProgram = await _sender.Send(
            new GetActiveUserProgramQuery(userId),
            cancellationToken);

        if (activeProgram?.ProgramId == programId)
        {
            return new ManageUserTrainingProgramDTO
            {
                UserProgramId = activeProgram.UserProgramId,
                ProgramId = activeProgram.ProgramId,
                Status = UserTrainingPrograms.Domain.Enums.UserTrainingProgramStatus.Active,
                Created = false
            };
        }

        if (activeProgram is not null && await HasInProgressSession(userId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The active program cannot be switched while a workout session is in progress. Finish or cancel the session first.");
        }

        var userProgramId = await _unitOfWork.ExecuteAsync(async () =>
        {
            if (activeProgram is not null)
            {
                var stopped = await _sender.Send(
                    new StopUserTrainingProgramCommand(activeProgram.UserProgramId),
                    cancellationToken);

                if (!stopped)
                {
                    throw new InvalidOperationException("The active program could not be stopped.");
                }
            }

            return await _sender.Send(
                new StartUserTrainingProgramCommand(userId, programId),
                cancellationToken);
        });

        return new ManageUserTrainingProgramDTO
        {
            UserProgramId = userProgramId,
            ProgramId = programId,
            Status = UserTrainingPrograms.Domain.Enums.UserTrainingProgramStatus.Active,
            Created = true
        };
    }

    public async Task<ManageUserTrainingProgramDTO> StopAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var activeProgram = await _sender.Send(
            new GetActiveUserProgramQuery(userId),
            cancellationToken);

        if (activeProgram is null)
        {
            throw new KeyNotFoundException("The user has no active training program.");
        }

        if (await HasInProgressSession(userId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The active program cannot be stopped while a workout session is in progress. Finish or cancel the session first.");
        }

        var stopped = await _unitOfWork.ExecuteAsync(async () =>
            await _sender.Send(
                new StopUserTrainingProgramCommand(activeProgram.UserProgramId),
                cancellationToken));

        if (!stopped)
        {
            throw new InvalidOperationException("The active program could not be stopped.");
        }

        return new ManageUserTrainingProgramDTO
        {
            UserProgramId = activeProgram.UserProgramId,
            ProgramId = activeProgram.ProgramId,
            Status = UserTrainingPrograms.Domain.Enums.UserTrainingProgramStatus.Stopped,
            Created = false
        };
    }

    private async Task EnsurePublishedProgram(
        int programId,
        CancellationToken cancellationToken)
    {
        var program = await _sender.Send(
            new GetTrainingProgramByIdQuery(programId),
            cancellationToken);

        if (program is null || program.Status != ProgramStatus.Published)
        {
            throw new KeyNotFoundException(
                "The selected training program does not exist or is not published.");
        }
    }

    private Task<bool> HasInProgressSession(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return _sender.Send(
            new GetInProgressWorkoutSessionQuery(userId),
            cancellationToken);
    }
}
