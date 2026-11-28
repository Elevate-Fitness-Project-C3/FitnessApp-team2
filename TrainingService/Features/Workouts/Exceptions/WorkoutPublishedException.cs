namespace TrainingService.Workout.Commands
{
    public class WorkoutPublishedException : Exception
    {
        public WorkoutPublishedException(string message) : base(message) { }
    }
}
