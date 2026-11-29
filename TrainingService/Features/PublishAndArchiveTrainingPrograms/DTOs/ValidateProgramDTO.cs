namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.DTOs
{
    public class ValidateProgramDTO
    {
        public int ProgramId { get; set; }

        public bool IsValid { get; set; }

        public List<string> Errors { get; set; } = new();
    }
}
