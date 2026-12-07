namespace TrainingService.Features.GetActiveUserProgram.Get
{
    public class GetActiveUserProgramDTO
    {
        public int UserProgramId { get; set; }

        public int ProgramId { get; set; }

        public Guid UserId { get; set; }
    }
}
