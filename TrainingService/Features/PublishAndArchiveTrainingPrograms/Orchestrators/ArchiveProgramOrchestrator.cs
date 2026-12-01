using MediatR;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Create;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Orchestrators
{
    public class ArchiveProgramOrchestrator
    {
        private readonly IMediator _mediator;

        public ArchiveProgramOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<bool> Execute(
            int programId,
            CancellationToken cancellationToken)
        {
            return await _mediator.Send(
                new ArchiveProgramCommand(programId),
                cancellationToken);
        }
    }
}
