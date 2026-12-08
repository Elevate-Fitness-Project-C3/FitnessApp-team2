using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Features.WorkoutSessions.Domain.Entities;

namespace TrainingService.Features.WorkoutSessions.Domain.Configurations;

public class SessionExerciseConfigurations : IEntityTypeConfiguration<SessionExercise>
{
    public void Configure(EntityTypeBuilder<SessionExercise> builder)
    {
        builder.ToTable("SessionExercises");

        builder.HasKey(se => se.Id);

        builder.Property(se => se.SessionId)
            .IsRequired();

        builder.Property(se => se.WorkoutExerciseId)
            .IsRequired();

        builder.Property(se => se.Status)
            .IsRequired();

        builder.Property(se => se.CompletedSets)
            .IsRequired(false);

        builder.Property(se => se.TotalReps)
            .IsRequired(false);

        builder.Property(se => se.DurationSeconds)
            .IsRequired(false);

        builder.Property(se => se.WeightKg)
            .IsRequired(false)
            .HasPrecision(6, 2);

        builder.Property(se => se.UpdatedAtUtc)
            .IsRequired();

        // Storage-level guarantee: one summary record per scheduled exercise inside a session
        builder.HasIndex(se => new { se.SessionId, se.WorkoutExerciseId })
            .IsUnique();

        builder.HasOne(se => se.WorkoutSession)
            .WithMany(ws => ws.SessionExercises)
            .HasForeignKey(se => se.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.WorkoutExercise)
            .WithMany()
            .HasForeignKey(se => se.WorkoutExerciseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
