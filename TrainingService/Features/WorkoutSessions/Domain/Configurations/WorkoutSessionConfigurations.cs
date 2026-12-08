using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Features.WorkoutSessions.Domain.Entities;

namespace TrainingService.Features.WorkoutSessions.Domain.Configurations;

public class WorkoutSessionConfigurations : IEntityTypeConfiguration<WorkoutSession>
{
    public void Configure(EntityTypeBuilder<WorkoutSession> builder)
    {
        builder.ToTable("WorkoutSessions");

        builder.HasKey(ws => ws.Id);

        builder.Property(ws => ws.UserId)
            .IsRequired();

        builder.Property(ws => ws.UserProgramId)
            .IsRequired();

        builder.Property(ws => ws.ProgramWorkoutId)
            .IsRequired();

        builder.Property(ws => ws.Status)
            .IsRequired();

        builder.Property(ws => ws.StartedAtUtc)
            .IsRequired();

        builder.Property(ws => ws.CompletedAtUtc)
            .IsRequired(false);

        builder.Property(ws => ws.CanceledAtUtc)
            .IsRequired(false);

        builder.Property(ws => ws.CompletionId)
            .IsRequired(false);

        // Storage-level guarantee: a user can have at most one InProgress (Status = 1) workout session
        builder.HasIndex(ws => ws.UserId)
            .IsUnique()
            .HasFilter("[Status] = 1");

        builder.HasIndex(ws => new { ws.UserProgramId, ws.ProgramWorkoutId, ws.Status });

        builder.HasOne(ws => ws.UserProgram)
            .WithMany(utp => utp.WorkoutSessions)
            .HasForeignKey(ws => ws.UserProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ws => ws.ProgramWorkout)
            .WithMany()
            .HasForeignKey(ws => ws.ProgramWorkoutId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
