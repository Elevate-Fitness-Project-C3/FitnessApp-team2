namespace TrainingService.Data;

using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;

// Legacy context type retained for historical migration designers and snapshot.
// Runtime repositories and startup migrations use TrainingProgramDbContext.
public class TrainingDbContext(DbContextOptions<TrainingDbContext> options) : DbContext(options)
{
    public DbSet<Exercise> Exercises => Set<Exercise>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrainingDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
