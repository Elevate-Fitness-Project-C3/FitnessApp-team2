using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.TrainingPrograms.Selection.Services;

public interface IActiveWorkoutSessionChecker
{
    Task<bool> HasInProgressSessionAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed class DbActiveWorkoutSessionChecker : IActiveWorkoutSessionChecker
{
    private readonly IGenericRepository<WorkoutSession> _sessionRepository;

    public DbActiveWorkoutSessionChecker(IGenericRepository<WorkoutSession> sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public Task<bool> HasInProgressSessionAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _sessionRepository.AnyAsync(
            ws => ws.UserId == userId && ws.Status == WorkoutSessionStatus.InProgress,
            cancellationToken);
    }
}
