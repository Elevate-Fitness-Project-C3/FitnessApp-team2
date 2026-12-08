using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgramWorkoutEntity = TrainingService.Features.ProgramWorkout.Domain.Entities.ProgramWorkout;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record ProgramWorkoutSummaryDto(
    int Id,
    int ProgramId,
    int WorkoutId,
    int WeekNumber,
    int DayNumber);

public record GetProgramWorkoutByIdQuery(int ProgramWorkoutId)
    : IRequest<ProgramWorkoutSummaryDto?>;

// Single generic repository handler: reads a scheduled slot of a training program
public sealed class GetProgramWorkoutByIdQueryHandler
    : IRequestHandler<GetProgramWorkoutByIdQuery, ProgramWorkoutSummaryDto?>
{
    private readonly IGenericRepository<ProgramWorkoutEntity> _repository;

    public GetProgramWorkoutByIdQueryHandler(IGenericRepository<ProgramWorkoutEntity> repository)
    {
        _repository = repository;
    }

    public async Task<ProgramWorkoutSummaryDto?> Handle(
        GetProgramWorkoutByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(pw => pw.Id == request.ProgramWorkoutId)
            .Select(pw => new ProgramWorkoutSummaryDto(
                pw.Id,
                pw.ProgramId,
                pw.WorkoutId,
                pw.WeekNumber,
                pw.DayNumber))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
