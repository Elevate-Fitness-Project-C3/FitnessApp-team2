using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Common.Results;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Commands;

public record CompleteWorkoutSessionCommand(
    int SessionId,
    Guid CompletionId,
    DateTime CompletedAtUtc) : IRequest<Result>;

// Single generic repository handler: marks an in progress session as completed (AC 04 / AC 05 / TR-U07)
public sealed class CompleteWorkoutSessionCommandHandler
    : IRequestHandler<CompleteWorkoutSessionCommand, Result>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CompleteWorkoutSessionCommand request,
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
                $"Workout session '{request.SessionId}' is already {session.Status} and cannot be completed again.");
        }

        await _unitOfWork.ExecuteAsync(async () =>
        {
            session.Status = WorkoutSessionStatus.Completed;
            session.CompletedAtUtc = request.CompletedAtUtc;
            session.CompletionId = request.CompletionId;

            _repository.Update(session);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        });

        return Result.Success();
    }
}
