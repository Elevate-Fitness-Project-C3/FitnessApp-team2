using MediatR;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.DTOs;
using TrainingService.Repositories.Interfaces;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;


namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Get
{
    public record GetPublishedProgramsQuery
     : IRequest<List<PublishedProgramDTO>>;

    public class GetPublishedProgramsQueryHandler
    : IRequestHandler<GetPublishedProgramsQuery,
        List<PublishedProgramDTO>>
    {
        private readonly IGenericRepository<TrainingProgramEntity> _repository;

        public GetPublishedProgramsQueryHandler(
            IGenericRepository<TrainingProgramEntity> repository)
        {
            _repository = repository;
        }

        public async Task<List<PublishedProgramDTO>> Handle(
            GetPublishedProgramsQuery request,
            CancellationToken cancellationToken)
        {
            var programs = await _repository.GetAllAsync(
                ct: cancellationToken);

            return programs.Where(p => p.Status == TrainingProgram.Enums.Enums.ProgramStatus.Published)
                .Select(p => new PublishedProgramDTO
                {
                    Id = p.Id,
                Goal = p.Goal,
                Level = p.Level,
                DurationWeeks = p.DurationWeeks,
                DaysPerWeek = p.DaysPerWeek,
                AccessTier = p.AccessTier,
                Description = p.Description,
                Status = p.Status
            }).ToList();
        }
    }
}
