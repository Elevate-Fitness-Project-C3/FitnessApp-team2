using MediatR;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Create;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.DTOs;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Orchestrators
{
    public class PublishProgramOrchestrator
    {
        private readonly IMediator _mediator;

        private readonly ValidateProgramOrchestrator _validator;

        public PublishProgramOrchestrator(
            IMediator mediator,
            ValidateProgramOrchestrator validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        public async Task<ValidateProgramDTO> Execute(
            int programId,
            CancellationToken cancellationToken)
        {
            // 1. Validate
            var validation = await _validator.Execute(
                programId,
                cancellationToken);

            if (!validation.IsValid)
                return validation;

            // 2. Publish
            var published = await _mediator.Send(
                new PublishProgramCommand(programId),
                cancellationToken);

            if (!published)
            {
                validation.IsValid = false;
                validation.Errors.Add(
                    "Program could not be published. Its status may have changed.");

                return validation;
            }

            return validation;
        }
    }
}
