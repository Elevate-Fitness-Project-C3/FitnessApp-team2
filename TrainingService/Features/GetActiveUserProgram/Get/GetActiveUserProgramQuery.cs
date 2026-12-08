namespace TrainingService.Features.GetActiveUserProgram.Get
{
    using MediatR;
    using Microsoft.EntityFrameworkCore;
    using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
    using TrainingService.Repositories.Interfaces;

    public record GetActiveUserProgramQuery(Guid UserId)
        : IRequest<GetActiveUserProgramDTO?>;

    public class GetActiveUserProgramQueryHandler : IRequestHandler<GetActiveUserProgramQuery, GetActiveUserProgramDTO?>
    {
        private readonly IGenericRepository<UserTrainingProgram> _repository;
        public GetActiveUserProgramQueryHandler(IGenericRepository<UserTrainingProgram> repository)
        {
            _repository = repository;
        }
        public async Task<GetActiveUserProgramDTO?> Handle(GetActiveUserProgramQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll()
                .Where(x =>
                  x.UserId == request.UserId &&
                    x.Status == UserTrainingProgramStatus.Active)
                  .Select(x => new GetActiveUserProgramDTO
        {
             UserProgramId = x.Id,
             ProgramId = x.ProgramId,
             UserId = x.UserId
         })
    .FirstOrDefaultAsync(cancellationToken);
            
        }
    }
}
