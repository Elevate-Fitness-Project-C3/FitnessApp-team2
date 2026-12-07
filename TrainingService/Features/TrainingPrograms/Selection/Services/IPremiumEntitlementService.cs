using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.TrainingPrograms.Selection.Services;

public interface IPremiumEntitlementService
{
    Task<bool> HasActiveEntitlementAsync(Guid userId, AccessTier accessTier, CancellationToken cancellationToken = default);
}

// Core-only MVP implementation: Premium programs may be viewed but cannot be activated
// without an implemented and valid entitlement source .
public sealed class CoreOnlyPremiumEntitlementService : IPremiumEntitlementService
{
    public Task<bool> HasActiveEntitlementAsync(Guid userId, AccessTier accessTier, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(accessTier == AccessTier.Free);
    }
}
