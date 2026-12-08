using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.TrainingPrograms.Selection.Queries;

public sealed record ProgramAttemptForSelectionDto(
    int AttemptId, int ProgramId, string Title,
    UserTrainingProgramStatus Status, bool WarningsConfirmed, DateTime StartedAtUtc);

public sealed record GetProgramAttemptForSelectionQuery(Guid UserId, int ProgramId, int? AttemptId = null)
    : IRequest<ProgramAttemptForSelectionDto?>;

public sealed class GetProgramAttemptForSelectionQueryHandler(IGenericRepository<UserTrainingProgram> repository)
    : IRequestHandler<GetProgramAttemptForSelectionQuery, ProgramAttemptForSelectionDto?>
{
    public Task<ProgramAttemptForSelectionDto?> Handle(
        GetProgramAttemptForSelectionQuery request, CancellationToken cancellationToken)
    {
        var query = repository.GetAll().AsNoTracking()
            .Where(x => x.UserId == request.UserId && x.ProgramId == request.ProgramId);

        query = request.AttemptId is int attemptId
            ? query.Where(x => x.Id == attemptId)
            : query.Where(x => x.Status == UserTrainingProgramStatus.Active);

        return query.Select(x => new ProgramAttemptForSelectionDto(
                x.Id, x.ProgramId, x.Program.Title, x.Status,
                x.WarningsConfirmed, x.StartedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
