using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.GetProgramWorkouts.Get;

public sealed record GetCompletedProgramWorkoutIdsQuery(int UserProgramId)
    : IRequest<List<int>>;

public sealed class GetCompletedProgramWorkoutIdsQueryHandler
    : IRequestHandler<GetCompletedProgramWorkoutIdsQuery, List<int>>
{
    private readonly IGenericRepository<TrainingService.Features.WorkoutSessions.Domain.Entities.WorkoutSession> _repository;

    public GetCompletedProgramWorkoutIdsQueryHandler(
        IGenericRepository<TrainingService.Features.WorkoutSessions.Domain.Entities.WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<List<int>> Handle(
        GetCompletedProgramWorkoutIdsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(session => session.UserProgramId == request.UserProgramId
                && session.Status == WorkoutSessionStatus.Completed)
            .Select(session => session.ProgramWorkoutId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
