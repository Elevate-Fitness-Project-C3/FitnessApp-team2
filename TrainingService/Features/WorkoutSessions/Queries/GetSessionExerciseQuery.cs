using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record GetSessionExerciseQuery(int SessionId, int WorkoutExerciseId)
    : IRequest<SessionExerciseSummaryDto?>;

// Single generic repository handler: reads the performance summary of one scheduled exercise
public sealed class GetSessionExerciseQueryHandler
    : IRequestHandler<GetSessionExerciseQuery, SessionExerciseSummaryDto?>
{
    private readonly IGenericRepository<SessionExercise> _repository;

    public GetSessionExerciseQueryHandler(IGenericRepository<SessionExercise> repository)
    {
        _repository = repository;
    }

    public async Task<SessionExerciseSummaryDto?> Handle(
        GetSessionExerciseQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(se => se.SessionId == request.SessionId
                          && se.WorkoutExerciseId == request.WorkoutExerciseId)
            .Select(se => new SessionExerciseSummaryDto(
                se.Id,
                se.WorkoutExerciseId,
                se.Status,
                se.CompletedSets,
                se.TotalReps,
                se.DurationSeconds,
                se.WeightKg,
                se.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
