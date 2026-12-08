using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record WorkoutSessionSummaryDto(
    int Id,
    Guid UserId,
    int UserProgramId,
    int ProgramWorkoutId,
    WorkoutSessionStatus Status,
    DateTime StartedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? CanceledAtUtc);

public record GetWorkoutSessionByIdQuery(int SessionId)
    : IRequest<WorkoutSessionSummaryDto?>;

// Single generic repository handler: reads a workout session by identity
public sealed class GetWorkoutSessionByIdQueryHandler
    : IRequestHandler<GetWorkoutSessionByIdQuery, WorkoutSessionSummaryDto?>
{
    private readonly IGenericRepository<WorkoutSession> _repository;

    public GetWorkoutSessionByIdQueryHandler(IGenericRepository<WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<WorkoutSessionSummaryDto?> Handle(
        GetWorkoutSessionByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(ws => ws.Id == request.SessionId)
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
