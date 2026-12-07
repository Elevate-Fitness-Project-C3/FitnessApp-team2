using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record UserTrainingProgramSummaryDto(
    int Id,
    int ProgramId,
    DateTime StartedAtUtc);

public record GetActiveUserTrainingProgramQuery(Guid UserId)
    : IRequest<UserTrainingProgramSummaryDto?>;

//reads the single Active program attempt of a user
public sealed class GetActiveUserTrainingProgramQueryHandler
    : IRequestHandler<GetActiveUserTrainingProgramQuery, UserTrainingProgramSummaryDto?>
{
    private readonly IGenericRepository<UserTrainingProgram> _repository;

    public GetActiveUserTrainingProgramQueryHandler(IGenericRepository<UserTrainingProgram> repository)
    {
        _repository = repository;
    }

    public async Task<UserTrainingProgramSummaryDto?> Handle(
        GetActiveUserTrainingProgramQuery request,
        CancellationToken cancellationToken)
    {
        // Direct projection via Select without eager Include overhead
        return await _repository.GetAll()
            .Where(utp => utp.UserId == request.UserId
                          && utp.Status == UserTrainingProgramStatus.Active)
            .Select(utp => new UserTrainingProgramSummaryDto(
                utp.Id,
                utp.ProgramId,
                utp.StartedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
