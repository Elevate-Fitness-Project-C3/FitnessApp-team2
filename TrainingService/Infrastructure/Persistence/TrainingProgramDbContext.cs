using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Features.ProgramWorkout.Domain.Entities;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingProgramEntity = TrainingService.Features.TrainingPrograms.Domain.Entities.TrainingProgram;
using WorkoutEntity = TrainingService.Workout.Entities.Workout;
using TrainingService.Workout.Entities;

namespace TrainingService.Infrastructure.Persistence
{
    public class TrainingProgramDbContext : DbContext
    {
        public TrainingProgramDbContext(
            DbContextOptions<TrainingProgramDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrainingProgramEntity> TrainingPrograms { get; set; }
        public DbSet<WorkoutEntity> Workouts { get; set; }
        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }
        public DbSet<ProgramWorkout> ProgramWorkouts { get; set; }
        public DbSet<UserTrainingProgram> UserTrainingPrograms { get; set; }
        public DbSet<WorkoutSession> WorkoutSessions { get; set; }
        public DbSet<SessionExercise> SessionExercises { get; set; }
        public DbSet<Exercise> Exercises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply configurations in this assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrainingProgramDbContext).Assembly);

            // The canonical TrainingProgramDbContext migration 20261124185041_AddWorkoutExercise
            // already creates Exercises. Preserve the current excluded mapping and snapshot;
            // do not apply the overlapping legacy TrainingDbContext migration chain.
            modelBuilder.Entity<Exercise>(b =>
            {
                b.ToTable("Exercises", t => t.ExcludeFromMigrations());
            });
        }
    }
}
