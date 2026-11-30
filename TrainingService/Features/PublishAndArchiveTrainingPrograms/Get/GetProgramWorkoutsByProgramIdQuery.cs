using MediatR;
using TrainingService.Repositories.Interfaces;
using ProgramWorkoutEntity = TrainingService.Features.ProgramWorkout.Domain.Entities.ProgramWorkout;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Get
{
    public record GetProgramWorkoutsByProgramIdQuery(int ProgramId)
    : IRequest<List<ProgramWorkoutEntity>>;


    public class GetProgramWorkoutsByProgramIdQueryHandler
    : IRequestHandler<GetProgramWorkoutsByProgramIdQuery, List<ProgramWorkoutEntity>>
    {
        private readonly IGenericRepository<ProgramWorkoutEntity> _repository;

        public GetProgramWorkoutsByProgramIdQueryHandler(
            IGenericRepository<ProgramWorkoutEntity> repository)
        {
            _repository = repository;
        }

        public async Task<List<ProgramWorkoutEntity>> Handle(
            GetProgramWorkoutsByProgramIdQuery request,
            CancellationToken cancellationToken)
        {
            var programWorkouts = await _repository.GetAllAsync(
                ct: cancellationToken);

            return programWorkouts
                .Where(pw => pw.ProgramId == request.ProgramId)
                .ToList();
        }
    }
}
