using MediatR;
using Microsoft.EntityFrameworkCore;
using ProgramWorkoutEntity = TrainingService.Features.ProgramWorkout.Domain.Entities.ProgramWorkout;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.Workouts.Queries
{
    public record IsWorkoutLinkedToPublishedProgramQuery(int WorkoutId) : IRequest<bool>;

    public class IsWorkoutLinkedToPublishedProgramQueryHandler
        : IRequestHandler<IsWorkoutLinkedToPublishedProgramQuery, bool>
    {
        private readonly IGenericRepository<ProgramWorkoutEntity> _programWorkoutRepository;

        public IsWorkoutLinkedToPublishedProgramQueryHandler(
            IGenericRepository<ProgramWorkoutEntity> programWorkoutRepository)
        {
            _programWorkoutRepository = programWorkoutRepository;
        }

        public async Task<bool> Handle(
            IsWorkoutLinkedToPublishedProgramQuery request,
            CancellationToken cancellationToken)
        {
            return await _programWorkoutRepository.GetAll()
                .AnyAsync(
                    pw => pw.WorkoutId == request.WorkoutId && pw.Program.Status == ProgramStatus.Published,
                    cancellationToken);
        }
    }
}
