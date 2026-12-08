using MediatR;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public sealed record StartUserTrainingProgramCommand(Guid UserId, int ProgramId)
    : IRequest<int>;

public sealed class StartUserTrainingProgramCommandHandler
    : IRequestHandler<StartUserTrainingProgramCommand, int>
{
    private readonly IGenericRepository<UserTrainingProgram> _repository;

    public StartUserTrainingProgramCommandHandler(
        IGenericRepository<UserTrainingProgram> repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        StartUserTrainingProgramCommand request,
        CancellationToken cancellationToken)
    {
        var userProgram = new UserTrainingProgram
        {
            UserId = request.UserId,
            ProgramId = request.ProgramId,
            Status = UserTrainingProgramStatus.Active,
            StartedAtUtc = DateTime.UtcNow
        };

        _repository.Add(userProgram);
        await _repository.SaveChangesAsync(cancellationToken);

        return userProgram.Id;
    }
}
