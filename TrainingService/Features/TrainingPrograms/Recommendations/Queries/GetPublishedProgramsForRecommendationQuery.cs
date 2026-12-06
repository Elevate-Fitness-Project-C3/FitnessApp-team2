using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Queries;

public sealed record PublishedProgramCandidateDto(
    int Id,
    string Title,
    string Goal,
    string Level,
    int DurationWeeks,
    int DaysPerWeek,
    AccessTier AccessTier,
    string Description
);

public sealed record GetPublishedProgramsForRecommendationQuery
    : IRequest<List<PublishedProgramCandidateDto>>;

// Single generic repository handler with direct SQL projection
public sealed class GetPublishedProgramsForRecommendationQueryHandler
    : IRequestHandler<GetPublishedProgramsForRecommendationQuery, List<PublishedProgramCandidateDto>>
{
    private readonly IGenericRepository<TrainingProgramEntity> _repository;

    public GetPublishedProgramsForRecommendationQueryHandler(
        IGenericRepository<TrainingProgramEntity> repository)
    {
        _repository = repository;
    }

    public async Task<List<PublishedProgramCandidateDto>> Handle(
        GetPublishedProgramsForRecommendationQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .AsNoTracking()
            .Where(p => p.Status == ProgramStatus.Published)
            .Select(p => new PublishedProgramCandidateDto(
                p.Id,
                p.Title,
                p.Goal,
                p.Level,
                p.DurationWeeks,
                p.DaysPerWeek,
                p.AccessTier,
                p.Description))
            .ToListAsync(cancellationToken);
    }
}
