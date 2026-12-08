namespace TrainingService.Features.TrainingPrograms.Selection.Services;

// Acquire within the same Training UnitOfWork transaction before reading lifecycle state.
// Session-start operations must acquire the same per-user lock and recheck eligibility.
public interface IProgramLifecycleLock
{
    Task AcquireAsync(Guid userId, CancellationToken cancellationToken);
}
