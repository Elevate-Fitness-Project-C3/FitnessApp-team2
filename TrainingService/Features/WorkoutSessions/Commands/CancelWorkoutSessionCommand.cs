using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Common.Results;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Commands;

public record CancelWorkoutSessionCommand(int SessionId) : IRequest<Result>;

// Single generic repository handler: marks an in progress session as canceled (AC 04)
public sealed class CancelWorkoutSessionCommandHandler
    : IRequestHandler<CancelWorkoutSessionCommand, Result>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CancelWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        var session = await _repository.GetAll(tracking: true)
            .FirstOrDefaultAsync(ws => ws.Id == request.SessionId, cancellationToken);

        if (session is null)
        {
            return Result.NotFound($"Workout session '{request.SessionId}' was not found.");
        }

        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return Result.Conflict(
                $"Workout session '{request.SessionId}' is already {session.Status} and cannot be canceled.");
        }

        await _unitOfWork.ExecuteAsync(async () =>
        {
            session.Status = WorkoutSessionStatus.Canceled;
            session.CanceledAtUtc = DateTime.UtcNow;

            _repository.Update(session);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        });

        return Result.Success();
    }
}
