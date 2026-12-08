using MediatR;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Commands;

public record StartWorkoutSessionCommand(
    Guid UserId,
    int UserProgramId,
    int ProgramWorkoutId) : IRequest<int>;

// Single generic repository handler: opens a new workout session for the active program
public sealed class StartWorkoutSessionCommandHandler
    : IRequestHandler<StartWorkoutSessionCommand, int>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public StartWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(
        StartWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var session = new WorkoutSession
            {
                UserId = request.UserId,
                UserProgramId = request.UserProgramId,
                ProgramWorkoutId = request.ProgramWorkoutId,
                Status = WorkoutSessionStatus.InProgress,
                StartedAtUtc = DateTime.UtcNow
            };

            _repository.Add(session);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return session.Id;
        });
    }
}
