using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.DTOs
{
    public class PublishedProgramDTO
    {
        public int Id { get; set; }

        public string Goal { get; set; }

        public string Level { get; set; }

        public int DurationWeeks { get; set; }

        public int DaysPerWeek { get; set; }

        public AccessTier AccessTier { get; set; }

        public string Description { get; set; }

        public ProgramStatus Status { get; set; }
    }
}
