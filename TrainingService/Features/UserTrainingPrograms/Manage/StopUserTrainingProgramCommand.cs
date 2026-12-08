using MediatR;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public sealed record StopUserTrainingProgramCommand(int UserProgramId) : IRequest<bool>;

public sealed class StopUserTrainingProgramCommandHandler
    : IRequestHandler<StopUserTrainingProgramCommand, bool>
{
    private readonly IGenericRepository<UserTrainingProgram> _repository;

    public StopUserTrainingProgramCommandHandler(
        IGenericRepository<UserTrainingProgram> repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        StopUserTrainingProgramCommand request,
        CancellationToken cancellationToken)
    {
        var userProgram = await _repository.FirstOrDefualtAsyc(
            attempt => attempt.Id == request.UserProgramId
                && attempt.Status == UserTrainingProgramStatus.Active,
            tracking: true,
            ct: cancellationToken);

        if (userProgram is null)
        {
            return false;
        }

        userProgram.Status = UserTrainingProgramStatus.Stopped;
        userProgram.StoppedAtUtc = DateTime.UtcNow;
        _repository.Update(userProgram);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
