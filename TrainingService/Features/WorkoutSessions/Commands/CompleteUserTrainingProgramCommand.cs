using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Common.Results;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Commands;

public record CompleteUserTrainingProgramCommand(
    int UserProgramId,
    DateTime CompletedAtUtc) : IRequest<Result>;

// Single generic repository handler: marks a UserTrainingProgram attempt as Completed (TR-U07 AC 03)
public sealed class CompleteUserTrainingProgramCommandHandler
    : IRequestHandler<CompleteUserTrainingProgramCommand, Result>
{
    private readonly IGenericRepository<UserTrainingProgram> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteUserTrainingProgramCommandHandler(
        IGenericRepository<UserTrainingProgram> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CompleteUserTrainingProgramCommand request,
        CancellationToken cancellationToken)
    {
        var attempt = await _repository.GetAll(tracking: true)
            .FirstOrDefaultAsync(utp => utp.Id == request.UserProgramId, cancellationToken);

        if (attempt is null)
        {
            return Result.NotFound($"User training program attempt '{request.UserProgramId}' was not found.");
        }

        if (attempt.Status == UserTrainingProgramStatus.Completed)
        {
            return Result.Success();
        }

        if (attempt.Status != UserTrainingProgramStatus.Active)
        {
            return Result.Conflict($"User training program attempt '{request.UserProgramId}' is {attempt.Status} and cannot be marked completed.");
        }

        await _unitOfWork.ExecuteAsync(async () =>
        {
            attempt.Status = UserTrainingProgramStatus.Completed;
            attempt.CompletedAtUtc = request.CompletedAtUtc;

            _repository.Update(attempt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        });

        return Result.Success();
    }
}
