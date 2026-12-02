using TrainingService.Features.UserTrainingPrograms.Domain.Enums;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;
using WorkoutSessionEntity = TrainingService.Features.WorkoutSessions.Domain.Entities.WorkoutSession;

namespace TrainingService.Features.UserTrainingPrograms.Domain.Entities;

public class UserTrainingProgram
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int ProgramId { get; set; }

    public UserTrainingProgramStatus Status { get; set; } = UserTrainingProgramStatus.Active;

    public bool WarningsConfirmed { get; set; }

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAtUtc { get; set; }

    public DateTime? StoppedAtUtc { get; set; }

    // Navigation properties
    public TrainingProgramEntity Program { get; set; } = null!;

    public ICollection<WorkoutSessionEntity> WorkoutSessions { get; set; } = new List<WorkoutSessionEntity>();
}
