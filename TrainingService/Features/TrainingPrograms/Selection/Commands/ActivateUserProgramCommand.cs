using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.TrainingPrograms.Selection.Commands;

public sealed record ActivateUserProgramCommand(
    Guid UserId,
    int ProgramId,
    bool WarningsConfirmed
) : IRequest<ActivatedUserProgramDto>;

public sealed record ActivatedUserProgramDto(
    int AttemptId,
    int ProgramId,
    string Status,
    bool WarningsConfirmed,
    DateTime StartedAtUtc,
    bool AlreadyActive
);

// Single generic repository handler: manages UserTrainingProgram activation atomically
public sealed class ActivateUserProgramCommandHandler
    : IRequestHandler<ActivateUserProgramCommand, ActivatedUserProgramDto>
{
    private readonly IGenericRepository<UserTrainingProgram> _userProgramRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateUserProgramCommandHandler(
        IGenericRepository<UserTrainingProgram> userProgramRepository,
        IUnitOfWork unitOfWork)
    {
        _userProgramRepository = userProgramRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ActivatedUserProgramDto> Handle(
        ActivateUserProgramCommand request,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var currentActive = await _userProgramRepository.GetAll(tracking: true)
                .FirstOrDefaultAsync(
                    utp => utp.UserId == request.UserId && utp.Status == UserTrainingProgramStatus.Active,
                    cancellationToken);

            if (currentActive is not null && currentActive.ProgramId == request.ProgramId)
            {
                return new ActivatedUserProgramDto(
                    currentActive.Id,
                    currentActive.ProgramId,
                    currentActive.Status.ToString(),
                    currentActive.WarningsConfirmed,
                    currentActive.StartedAtUtc,
                    AlreadyActive: true);
            }

            if (currentActive is not null)
            {
                currentActive.Status = UserTrainingProgramStatus.Stopped;
                currentActive.StoppedAtUtc = DateTime.UtcNow;
                _userProgramRepository.Update(currentActive);
                // Flush before inserting new Active row to satisfy filtered unique index (Status = 1)
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var nextAttempt = new UserTrainingProgram
            {
                UserId = request.UserId,
                ProgramId = request.ProgramId,
                Status = UserTrainingProgramStatus.Active,
                WarningsConfirmed = request.WarningsConfirmed,
                StartedAtUtc = DateTime.UtcNow
            };

            _userProgramRepository.Add(nextAttempt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ActivatedUserProgramDto(
                nextAttempt.Id,
                nextAttempt.ProgramId,
                nextAttempt.Status.ToString(),
                nextAttempt.WarningsConfirmed,
                nextAttempt.StartedAtUtc,
                AlreadyActive: false);
        });
    }
}
