namespace TrainingService.Features.GetActiveUserProgram.Get
{
    using MediatR;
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
            var activeUserProgram = await _repository.FirstOrDefualtAsyc(
                userProgram => userProgram.UserId == request.UserId
                    && userProgram.Status == UserTrainingProgramStatus.Active,
                ct: cancellationToken);
            if (activeUserProgram == null)
            {
                return null;
            }
            return new GetActiveUserProgramDTO
            {
                UserProgramId = activeUserProgram.Id,
                ProgramId = activeUserProgram.ProgramId,
                UserId = activeUserProgram.UserId
            };
        }
    }
}
