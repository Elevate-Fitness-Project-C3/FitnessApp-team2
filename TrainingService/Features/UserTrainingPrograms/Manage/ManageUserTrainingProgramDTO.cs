using TrainingService.Features.UserTrainingPrograms.Domain.Enums;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public sealed class ManageUserTrainingProgramDTO
{
    public int UserProgramId { get; set; }
    public int ProgramId { get; set; }
    public UserTrainingProgramStatus Status { get; set; }
    public bool Created { get; set; }
}
