using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record GetInProgressWorkoutSessionQuery(Guid UserId)
    : IRequest<WorkoutSessionSummaryDto?>;

// reads the single open session of a user
public sealed class GetInProgressWorkoutSessionQueryHandler
    : IRequestHandler<GetInProgressWorkoutSessionQuery, WorkoutSessionSummaryDto?>
{
    private readonly IGenericRepository<WorkoutSession> _repository;

    public GetInProgressWorkoutSessionQueryHandler(IGenericRepository<WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<WorkoutSessionSummaryDto?> Handle(
        GetInProgressWorkoutSessionQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(ws => ws.UserId == request.UserId
                          && ws.Status == WorkoutSessionStatus.InProgress)
            .Select(ws => new WorkoutSessionSummaryDto(
                ws.Id,
                ws.UserId,
                ws.UserProgramId,
                ws.ProgramWorkoutId,
                ws.Status,
                ws.StartedAtUtc,
                ws.CompletedAtUtc,
                ws.CanceledAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
