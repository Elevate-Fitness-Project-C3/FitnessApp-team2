using System;

namespace Gym.Contracts;

public sealed record WorkoutCompleted(
    Guid CompletionId,
    int SessionId,
    Guid UserId,
    int ProgramId,
    int ProgramWorkoutId,
    DateTime CompletedAtUtc,
    int Version = 1
);
