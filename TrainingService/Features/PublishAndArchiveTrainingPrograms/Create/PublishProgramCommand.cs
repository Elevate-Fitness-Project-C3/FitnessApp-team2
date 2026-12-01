using MediatR;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Create
{
    public record PublishProgramCommand(int ProgramId)
     : IRequest<bool>;

    public class PublishProgramCommandHandler
    : IRequestHandler<PublishProgramCommand, bool>
    {
        private readonly IGenericRepository<TrainingProgramEntity> _repository;

        public PublishProgramCommandHandler(
            IGenericRepository<TrainingProgramEntity> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            PublishProgramCommand request,
            CancellationToken cancellationToken)
        {
            var program = await _repository.FirstOrDefualtAsyc(
                p => p.Id == request.ProgramId,
                ct: cancellationToken);

            if (program == null)
                return false;

            if (program.Status != ProgramStatus.Draft)
                return false;

            program.Status = ProgramStatus.Published;

            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
