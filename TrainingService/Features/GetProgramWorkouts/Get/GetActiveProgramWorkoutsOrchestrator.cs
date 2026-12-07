using MediatR;
using TrainingService.Features.GetActiveUserProgram.Get;

namespace TrainingService.Features.GetProgramWorkouts.Get;

public sealed class GetActiveProgramWorkoutsOrchestrator
{
    private readonly ISender _sender;

    public GetActiveProgramWorkoutsOrchestrator(ISender sender)
    {
        _sender = sender;
    }

    public async Task<GetProgramWorkoutScheduleDTO?> Execute(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var activeProgram = await _sender.Send(
            new GetActiveUserProgramQuery(userId),
            cancellationToken);

        if (activeProgram is null)
        {
            return null;
        }

        var scheduleTask = _sender.Send(
            new GetProgramWorkoutsQuery(activeProgram.ProgramId),
            cancellationToken);
        var completedTask = _sender.Send(
            new GetCompletedProgramWorkoutIdsQuery(activeProgram.UserProgramId),
            cancellationToken);

        await Task.WhenAll(scheduleTask, completedTask);

        var schedule = await scheduleTask;
        var completedSlotIds = (await completedTask).ToHashSet();
        var slots = schedule
            .Select(slot => ToSlotDto(slot, completedSlotIds.Contains(slot.ProgramWorkoutId)))
            .ToList();

        return new GetProgramWorkoutScheduleDTO
        {
            UserProgramId = activeProgram.UserProgramId,
            ProgramId = activeProgram.ProgramId,
            TotalSlots = slots.Count,
            CompletedSlots = slots.Count(slot => slot.IsCompleted),
            CompletionPercentage = slots.Count == 0
                ? 0
                : Math.Round(slots.Count(slot => slot.IsCompleted) * 100m / slots.Count, 2),
            SuggestedNextSlot = slots.FirstOrDefault(slot => !slot.IsCompleted),
            Weeks = slots
                .GroupBy(slot => slot.WeekNumber)
                .OrderBy(week => week.Key)
                .Select(week => new GetProgramWorkoutWeekDTO
                {
                    WeekNumber = week.Key,
                    Days = week
                        .OrderBy(slot => slot.DayNumber)
                        .Select(slot => new GetProgramWorkoutDayDTO
                        {
                            DayNumber = slot.DayNumber,
                            Slot = slot
                        })
                        .ToList()
                })
                .ToList()
        };
    }

    private static GetProgramWorkoutSlotDTO ToSlotDto(
        GetProgramWorkoutsDTO slot,
        bool isCompleted)
    {
        return new GetProgramWorkoutSlotDTO
        {
            ProgramWorkoutId = slot.ProgramWorkoutId,
            WorkoutId = slot.WorkoutId,
            WeekNumber = slot.WeekNumber,
            DayNumber = slot.DayNumber,
            IsCompleted = isCompleted,
            IsSelectable = !isCompleted
        };
    }
}
