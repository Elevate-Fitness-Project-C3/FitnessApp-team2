using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.GetActiveUserProgram.Get;

public record GetActiveUserProgramQuery(Guid UserId) : IRequest<GetActiveUserProgramDTO?>;

public class GetActiveUserProgramQueryHandler(IGenericRepository<UserTrainingProgram> repository)
    : IRequestHandler<GetActiveUserProgramQuery, GetActiveUserProgramDTO?>
{
    public Task<GetActiveUserProgramDTO?> Handle(GetActiveUserProgramQuery request, CancellationToken cancellationToken)
        => repository.GetAll().AsNoTracking()
            .Where(x => x.UserId == request.UserId && x.Status == UserTrainingProgramStatus.Active)
            .Select(x => new GetActiveUserProgramDTO
            {
                UserProgramId = x.Id,
                ProgramId = x.ProgramId,
                UserId = x.UserId
            })
            .FirstOrDefaultAsync(cancellationToken);
}
