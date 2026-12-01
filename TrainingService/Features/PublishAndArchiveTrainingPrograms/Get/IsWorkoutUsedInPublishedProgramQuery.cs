using MediatR;
using TrainingService.Features.TrainingPrograms.Get;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Get
{
    public record IsWorkoutUsedInPublishedProgramQuery(int WorkoutId)
     : IRequest<bool>;

    public class IsWorkoutUsedInPublishedProgramQueryHandler
        : IRequestHandler<IsWorkoutUsedInPublishedProgramQuery, bool>
    {
        private readonly IGenericRepository<ProgramWorkout.Domain.Entities.ProgramWorkout> _repository;
        private readonly IMediator _mediator;
        public IsWorkoutUsedInPublishedProgramQueryHandler(
            IGenericRepository<ProgramWorkout.Domain.Entities.ProgramWorkout> repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<bool> Handle(IsWorkoutUsedInPublishedProgramQuery request, CancellationToken cancellationToken)
        {
            var slots = await _repository.GetAllAsync(
                ct: cancellationToken);

            slots = slots.Where(pw => pw.WorkoutId == request.WorkoutId);

            foreach (var slot in slots)
            {
                var program = await _mediator.Send(
                    new GetTrainingProgramByIdQuery(slot.ProgramId),
                    cancellationToken);

                if (program?.Status == ProgramStatus.Published)
                    return true;
            }

            return false;
        }
    }

}
