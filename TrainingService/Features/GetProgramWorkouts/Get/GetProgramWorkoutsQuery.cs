using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.ProgramWorkout.Domain.Entities;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.GetProgramWorkouts.Get
{
    public record GetProgramWorkoutsQuery(int ProgramId)
    : IRequest<List<GetProgramWorkoutsDTO>>;


    public class GetProgramWorkoutsQueryHandler : IRequestHandler<GetProgramWorkoutsQuery, List<GetProgramWorkoutsDTO>>
    {
        private readonly IGenericRepository<ProgramWorkout.Domain.Entities.ProgramWorkout> _repository;
        public GetProgramWorkoutsQueryHandler(IGenericRepository<ProgramWorkout.Domain.Entities.ProgramWorkout> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetProgramWorkoutsDTO>> Handle(GetProgramWorkoutsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll()
              .Where(pw => pw.ProgramId == request.ProgramId)
              .OrderBy(pw => pw.WeekNumber)
              .ThenBy(pw => pw.DayNumber)
              .Select(pw => new GetProgramWorkoutsDTO
            {
                ProgramWorkoutId = pw.Id,
                WorkoutId = pw.WorkoutId,
                WeekNumber = pw.WeekNumber,
                DayNumber = pw.DayNumber
            })
            .ToListAsync(cancellationToken);

        }
    }
}
