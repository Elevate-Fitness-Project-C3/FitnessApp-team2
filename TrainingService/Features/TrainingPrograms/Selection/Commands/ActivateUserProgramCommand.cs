using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.TrainingPrograms.Selection.Commands;

public sealed record ActivateUserProgramCommand(Guid UserId, int ProgramId, bool WarningsConfirmed)
    : IRequest<int>;

public sealed class ActivateUserProgramCommandHandler(
    IGenericRepository<UserTrainingProgram> repository,
    IUnitOfWork unitOfWork,
    IProgramLifecycleLock lifecycleLock)
    : IRequestHandler<ActivateUserProgramCommand, int>
{
    public Task<int> Handle(ActivateUserProgramCommand request, CancellationToken cancellationToken)
    {
        return unitOfWork.ExecuteAsync(async () =>
        {
            await lifecycleLock.AcquireAsync(request.UserId, cancellationToken);

            var current = await repository.GetAll(tracking: true)
                .SingleOrDefaultAsync(x => x.UserId == request.UserId &&
                    x.Status == UserTrainingProgramStatus.Active, cancellationToken);

            // Re-selecting the same active attempt is a read-equivalent no-op.
            if (current is not null && current.ProgramId == request.ProgramId)
                return current.Id;

            if (await repository.GetAll().AnyAsync(x => x.UserId == request.UserId &&
                    x.WorkoutSessions.Any(s => s.Status == WorkoutSessionStatus.InProgress),
                    cancellationToken))
                throw new ProgramNotEligibleException(StatusCodes.Status409Conflict,
                    "Active Workout Session In Progress",
                    "Finish or cancel the active workout session before switching programs.");

            var now = DateTime.UtcNow;
            if (current is not null)
            {
                current.Status = UserTrainingProgramStatus.Stopped;
                current.StoppedAtUtc = now;

                // Flush the stopped attempt before inserting an Active row.
                // Both saves remain inside the same UnitOfWork transaction.
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var next = new UserTrainingProgram
            {
                UserId = request.UserId,
                ProgramId = request.ProgramId,
                Status = UserTrainingProgramStatus.Active,
                WarningsConfirmed = request.WarningsConfirmed,
                StartedAtUtc = now
            };
            repository.Add(next);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return next.Id;
        });
    }
}
