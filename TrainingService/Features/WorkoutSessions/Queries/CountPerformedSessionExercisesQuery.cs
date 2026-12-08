using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record CountPerformedSessionExercisesQuery(int SessionId)
    : IRequest<int>;

//counts the performed exercises of a session
public sealed class CountPerformedSessionExercisesQueryHandler
    : IRequestHandler<CountPerformedSessionExercisesQuery, int>
{
    private readonly IGenericRepository<SessionExercise> _repository;

    public CountPerformedSessionExercisesQueryHandler(IGenericRepository<SessionExercise> repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        CountPerformedSessionExercisesQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.CountAsync(
            se => se.SessionId == request.SessionId
                  && se.Status == SessionExerciseStatus.Performed,
            cancellationToken);
    }
}
