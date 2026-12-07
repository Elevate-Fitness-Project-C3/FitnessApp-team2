using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using TrainingService.Infrastructure.Persistence;

namespace TrainingService.Repositories.Classes;

public sealed class SqlProgramLifecycleLock(TrainingProgramDbContext context) : IProgramLifecycleLock
{
    public async Task AcquireAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("The lifecycle lock requires an active transaction.");

        var resource = $"training-lifecycle:{userId:D}";
        try
        {
            await context.Database.ExecuteSqlInterpolatedAsync($@"
                DECLARE @lockResult int;
                EXEC @lockResult = sys.sp_getapplock
                    @Resource = {resource}, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @lockResult < 0
                    THROW 51004, 'Training lifecycle lock unavailable.', 1;",
                cancellationToken);
        }
        catch (SqlException exception) when (exception.Number == 51004)
        {
            throw new ProgramNotEligibleException(
                StatusCodes.Status409Conflict, "Training Lifecycle Busy",
                "Another training lifecycle operation is in progress. Retry the request.");
        }
    }
}
