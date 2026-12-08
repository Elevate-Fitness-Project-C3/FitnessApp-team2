using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.TrainingPrograms.Selection.Commands;

public sealed record StopActiveUserProgramCommand(Guid UserId) : IRequest<bool>;

public sealed class StopActiveUserProgramCommandHandler(
    IGenericRepository<UserTrainingProgram> repository,
    IUnitOfWork unitOfWork,
    IProgramLifecycleLock lifecycleLock)
    : IRequestHandler<StopActiveUserProgramCommand, bool>
{
    public Task<bool> Handle(StopActiveUserProgramCommand request, CancellationToken cancellationToken)
    {
        return unitOfWork.ExecuteAsync(async () =>
        {
            await lifecycleLock.AcquireAsync(request.UserId, cancellationToken);

            var current = await repository.GetAll(tracking: true)
                .SingleOrDefaultAsync(x => x.UserId == request.UserId &&
                    x.Status == UserTrainingProgramStatus.Active, cancellationToken);
            if (current is null)
                return false;

            if (await repository.GetAll().AnyAsync(x => x.UserId == request.UserId &&
                    x.WorkoutSessions.Any(s => s.Status == WorkoutSessionStatus.InProgress),
                    cancellationToken))
                throw new ProgramNotEligibleException(StatusCodes.Status409Conflict,
                    "Active Workout Session In Progress",
                    "Finish or cancel the active workout session before stopping your program.");

            current.Status = UserTrainingProgramStatus.Stopped;
            current.StoppedAtUtc = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        });
    }
}
