namespace TrainingService.Features.GetProgramWorkouts.Get
{
    public class GetProgramWorkoutsDTO
    {
        public int ProgramWorkoutId { get; set; }

        public int WorkoutId { get; set; }

        public int WeekNumber { get; set; }

        public int DayNumber { get; set; }
    }
}
