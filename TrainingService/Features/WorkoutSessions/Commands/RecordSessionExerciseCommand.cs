using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Common.Results;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Commands;

public record RecordSessionExerciseCommand(
    int SessionId,
    int WorkoutExerciseId,
    SessionExerciseStatus Status,
    int? CompletedSets,
    int? TotalReps,
    int? DurationSeconds,
    decimal? WeightKg) : IRequest<Result>;

// Single generic repository handler: upserts the performance summary of one scheduled exercise
public sealed class RecordSessionExerciseCommandHandler
    : IRequestHandler<RecordSessionExerciseCommand, Result>
{
    private readonly IGenericRepository<SessionExercise> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RecordSessionExerciseCommandHandler(
        IGenericRepository<SessionExercise> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        RecordSessionExerciseCommand request,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var existing = await _repository.GetAll(tracking: true)
                .FirstOrDefaultAsync(
                    se => se.SessionId == request.SessionId
                          && se.WorkoutExerciseId == request.WorkoutExerciseId,
                    cancellationToken);

            if (existing is null)
            {
                _repository.Add(new SessionExercise
                {
                    SessionId = request.SessionId,
                    WorkoutExerciseId = request.WorkoutExerciseId,
                    Status = request.Status,
                    CompletedSets = request.CompletedSets,
                    TotalReps = request.TotalReps,
                    DurationSeconds = request.DurationSeconds,
                    WeightKg = request.WeightKg,
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }
            else
            {
                existing.Status = request.Status;
                existing.CompletedSets = request.CompletedSets;
                existing.TotalReps = request.TotalReps;
                existing.DurationSeconds = request.DurationSeconds;
                existing.WeightKg = request.WeightKg;
                existing.UpdatedAtUtc = DateTime.UtcNow;

                _repository.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        });

        return Result.Success();
    }
}
