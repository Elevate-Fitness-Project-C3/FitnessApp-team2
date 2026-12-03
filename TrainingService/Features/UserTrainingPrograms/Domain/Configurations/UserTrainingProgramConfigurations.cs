using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingService.Features.UserTrainingPrograms.Domain.Entities;

namespace TrainingService.Features.UserTrainingPrograms.Domain.Configurations;

public class UserTrainingProgramConfigurations : IEntityTypeConfiguration<UserTrainingProgram>
{
    public void Configure(EntityTypeBuilder<UserTrainingProgram> builder)
    {
        builder.ToTable("UserTrainingPrograms");

        builder.HasKey(utp => utp.Id);

        builder.Property(utp => utp.UserId)
            .IsRequired();

        builder.Property(utp => utp.ProgramId)
            .IsRequired();

        builder.Property(utp => utp.Status)
            .IsRequired();

        builder.Property(utp => utp.WarningsConfirmed)
            .IsRequired();

        builder.Property(utp => utp.StartedAtUtc)
            .IsRequired();

        builder.Property(utp => utp.CompletedAtUtc)
            .IsRequired(false);

        builder.Property(utp => utp.StoppedAtUtc)
            .IsRequired(false);

        // Storage-level guarantee: a user can have at most one Active (Status = 1) program attempt
        builder.HasIndex(utp => utp.UserId)
            .IsUnique()
            .HasFilter("[Status] = 1");

        builder.HasIndex(utp => new { utp.UserId, utp.ProgramId });

        builder.HasOne(utp => utp.Program)
            .WithMany()
            .HasForeignKey(utp => utp.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
