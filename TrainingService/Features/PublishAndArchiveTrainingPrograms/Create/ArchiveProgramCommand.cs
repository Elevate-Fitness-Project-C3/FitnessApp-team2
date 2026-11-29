using MediatR;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;


namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Create
{
    public record ArchiveProgramCommand(int ProgramId)
    : IRequest<bool>;

    public class ArchiveProgramCommandHandler
    : IRequestHandler<ArchiveProgramCommand, bool>
    {
        private readonly IGenericRepository<TrainingProgramEntity> _repository;

        public ArchiveProgramCommandHandler(
            IGenericRepository<TrainingProgramEntity> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            ArchiveProgramCommand request,
            CancellationToken cancellationToken)
        {
            var program = await _repository.FirstOrDefualtAsyc(
                p => p.Id == request.ProgramId,
                ct: cancellationToken);

            if (program == null)
                return false;

            if (program.Status != ProgramStatus.Published)
                return false;

            program.Status = ProgramStatus.Archived;

            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
