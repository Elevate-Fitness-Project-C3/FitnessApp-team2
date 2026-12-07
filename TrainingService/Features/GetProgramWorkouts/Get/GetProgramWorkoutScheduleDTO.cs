namespace TrainingService.Features.GetProgramWorkouts.Get;

public sealed class GetProgramWorkoutScheduleDTO
{
    public int UserProgramId { get; set; }
    public int ProgramId { get; set; }
    public int TotalSlots { get; set; }
    public int CompletedSlots { get; set; }
    public decimal CompletionPercentage { get; set; }
    public GetProgramWorkoutSlotDTO? SuggestedNextSlot { get; set; }
    public List<GetProgramWorkoutWeekDTO> Weeks { get; set; } = [];
}

public sealed class GetProgramWorkoutWeekDTO
{
    public int WeekNumber { get; set; }
    public List<GetProgramWorkoutDayDTO> Days { get; set; } = [];
}

public sealed class GetProgramWorkoutDayDTO
{
    public int DayNumber { get; set; }
    public GetProgramWorkoutSlotDTO? Slot { get; set; }
}

public sealed class GetProgramWorkoutSlotDTO
{
    public int ProgramWorkoutId { get; set; }
    public int WorkoutId { get; set; }
    public int WeekNumber { get; set; }
    public int DayNumber { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsSelectable { get; set; }
}
