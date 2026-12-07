using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Repositories.Interfaces;
using static TrainingService.TrainingProgram.Enums.Enums;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;

namespace TrainingService.Features.TrainingPrograms.Selection.Queries;

public sealed record ProgramSelectionCandidateDto(
    int Id,
    string Title,
    string Goal,
    string Level,
    int DurationWeeks,
    int DaysPerWeek,
    AccessTier AccessTier,
    ProgramStatus Status
);

public sealed record GetProgramForSelectionQuery(int ProgramId)
    : IRequest<ProgramSelectionCandidateDto?>;

// Single generic repository handler with direct SQL projection
public sealed class GetProgramForSelectionQueryHandler
    : IRequestHandler<GetProgramForSelectionQuery, ProgramSelectionCandidateDto?>
{
    private readonly IGenericRepository<TrainingProgramEntity> _repository;

    public GetProgramForSelectionQueryHandler(IGenericRepository<TrainingProgramEntity> repository)
    {
        _repository = repository;
    }

    public async Task<ProgramSelectionCandidateDto?> Handle(
        GetProgramForSelectionQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .AsNoTracking()
            .Where(p => p.Id == request.ProgramId)
            .Select(p => new ProgramSelectionCandidateDto(
                p.Id,
                p.Title,
                p.Goal,
                p.Level,
                p.DurationWeeks,
                p.DaysPerWeek,
                p.AccessTier,
                p.Status))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
