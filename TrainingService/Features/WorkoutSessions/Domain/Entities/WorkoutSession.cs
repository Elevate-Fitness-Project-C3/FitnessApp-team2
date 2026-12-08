using TrainingService.Features.WorkoutSessions.Domain.Enums;
using ProgramWorkoutEntity = TrainingService.Features.ProgramWorkout.Domain.Entities.ProgramWorkout;
using UserTrainingProgramEntity = TrainingService.Features.UserTrainingPrograms.Domain.Entities.UserTrainingProgram;

namespace TrainingService.Features.WorkoutSessions.Domain.Entities;

public class WorkoutSession
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int UserProgramId { get; set; }

    public int ProgramWorkoutId { get; set; }

    public WorkoutSessionStatus Status { get; set; } = WorkoutSessionStatus.InProgress;

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAtUtc { get; set; }

    public DateTime? CanceledAtUtc { get; set; }

    public Guid? CompletionId { get; set; }

    // Navigation properties
    public UserTrainingProgramEntity UserProgram { get; set; } = null!;

    public ProgramWorkoutEntity ProgramWorkout { get; set; } = null!;

    public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();
}
