using MediatR;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;
using WorkoutSessionEntity = TrainingService.Features.WorkoutSessions.Domain.Entities.WorkoutSession;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public sealed record GetInProgressWorkoutSessionQuery(Guid UserId) : IRequest<bool>;

public sealed class GetInProgressWorkoutSessionQueryHandler
    : IRequestHandler<GetInProgressWorkoutSessionQuery, bool>
{
    private readonly IGenericRepository<WorkoutSessionEntity> _repository;

    public GetInProgressWorkoutSessionQueryHandler(
        IGenericRepository<WorkoutSessionEntity> repository)
    {
        _repository = repository;
    }

    public Task<bool> Handle(
        GetInProgressWorkoutSessionQuery request,
        CancellationToken cancellationToken)
    {
        return _repository.AnyAsync(
            session => session.UserId == request.UserId
                && session.Status == WorkoutSessionStatus.InProgress,
            cancellationToken);
    }
}
