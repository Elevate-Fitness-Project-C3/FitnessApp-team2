/*
	FitnessApp demo data
	Run this script in SSMS against the TrainingService database after its EF migrations have completed.
	The default local database is TrainingProgramDb.
*/

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
	BEGIN TRANSACTION;

	IF OBJECT_ID(N'dbo.TrainingPrograms', N'U') IS NULL
		THROW 51000, 'TrainingPrograms does not exist. Apply TrainingService migrations first or select the TrainingProgramDb database.', 1;
	IF OBJECT_ID(N'dbo.Exercises', N'U') IS NULL
		THROW 51001, 'Exercises does not exist. Apply TrainingService migrations first.', 1;
	IF OBJECT_ID(N'dbo.Workouts', N'U') IS NULL
		THROW 51002, 'Workouts does not exist. Apply TrainingService migrations first.', 1;
	IF OBJECT_ID(N'dbo.WorkoutExercises', N'U') IS NULL
		THROW 51003, 'WorkoutExercises does not exist. Apply TrainingService migrations first.', 1;
	IF OBJECT_ID(N'dbo.ProgramWorkouts', N'U') IS NULL
		THROW 51004, 'ProgramWorkouts does not exist. Apply TrainingService migrations first.', 1;
	IF OBJECT_ID(N'dbo.UserTrainingPrograms', N'U') IS NULL
		THROW 51005, 'UserTrainingPrograms does not exist. Apply TrainingService migrations first.', 1;
	IF OBJECT_ID(N'dbo.WorkoutSessions', N'U') IS NULL
		THROW 51006, 'WorkoutSessions does not exist. Apply TrainingService migrations first.', 1;

	DECLARE @Now datetime2 = SYSUTCDATETIME();

	/* Exercises */
	IF EXISTS (SELECT 1 FROM dbo.Exercises WHERE Id = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa')
		UPDATE dbo.Exercises SET Name = N'Barbell Squat', Instructions = N'Keep your chest up and lower under control.', TargetMuscleGroup = N'Legs', TrackingType = N'Reps', IsActive = 1, UpdatedAtUtc = @Now WHERE Id = 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa';
	ELSE
		INSERT INTO dbo.Exercises (Id, Name, Instructions, TargetMuscleGroup, TrackingType, IsActive, CreatedAtUtc, UpdatedAtUtc) VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', N'Barbell Squat', N'Keep your chest up and lower under control.', N'Legs', N'Reps', 1, @Now, NULL);

	IF EXISTS (SELECT 1 FROM dbo.Exercises WHERE Id = 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb')
		UPDATE dbo.Exercises SET Name = N'Push-Up', Instructions = N'Keep your body straight and lower your chest toward the floor.', TargetMuscleGroup = N'Chest', TrackingType = N'Reps', IsActive = 1, UpdatedAtUtc = @Now WHERE Id = 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb';
	ELSE
		INSERT INTO dbo.Exercises (Id, Name, Instructions, TargetMuscleGroup, TrackingType, IsActive, CreatedAtUtc, UpdatedAtUtc) VALUES ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', N'Push-Up', N'Keep your body straight and lower your chest toward the floor.', N'Chest', N'Reps', 1, @Now, NULL);

	/* Training programs */
	IF EXISTS (SELECT 1 FROM dbo.TrainingPrograms WHERE Id = 1001)
		UPDATE dbo.TrainingPrograms SET Title = N'Beginner Strength Builder', Goal = N'Strength', Level = N'Beginner', DurationWeeks = 4, DaysPerWeek = 3, AccessTier = 1, Description = N'A simple full-body strength program for beginners.', Status = 2 WHERE Id = 1001;
	ELSE
	BEGIN
		SET IDENTITY_INSERT dbo.TrainingPrograms ON;
		INSERT INTO dbo.TrainingPrograms (Id, Title, Goal, Level, DurationWeeks, DaysPerWeek, AccessTier, Description, Status) VALUES (1001, N'Beginner Strength Builder', N'Strength', N'Beginner', 4, 3, 1, N'A simple full-body strength program for beginners.', 2);
		SET IDENTITY_INSERT dbo.TrainingPrograms OFF;
	END;

	IF EXISTS (SELECT 1 FROM dbo.TrainingPrograms WHERE Id = 1002)
		UPDATE dbo.TrainingPrograms SET Title = N'Premium Home Fitness', Goal = N'Fitness', Level = N'Intermediate', DurationWeeks = 6, DaysPerWeek = 4, AccessTier = 2, Description = N'A premium home program using efficient bodyweight movements.', Status = 1 WHERE Id = 1002;
	ELSE
	BEGIN
		SET IDENTITY_INSERT dbo.TrainingPrograms ON;
		INSERT INTO dbo.TrainingPrograms (Id, Title, Goal, Level, DurationWeeks, DaysPerWeek, AccessTier, Description, Status) VALUES (1002, N'Premium Home Fitness', N'Fitness', N'Intermediate', 6, 4, 2, N'A premium home program using efficient bodyweight movements.', 1);
		SET IDENTITY_INSERT dbo.TrainingPrograms OFF;
	END;

	/* Workouts */
	IF EXISTS (SELECT 1 FROM dbo.Workouts WHERE Id = 2001)
		UPDATE dbo.Workouts SET Title = N'Full Body Basics', Description = N'Foundational lower and upper body movements.', Difficulty = N'Beginner', EstimatedDurationMinutes = 30 WHERE Id = 2001;
	ELSE
	BEGIN
		SET IDENTITY_INSERT dbo.Workouts ON;
		INSERT INTO dbo.Workouts (Id, Title, Description, Difficulty, EstimatedDurationMinutes) VALUES (2001, N'Full Body Basics', N'Foundational lower and upper body movements.', N'Beginner', 30);
		SET IDENTITY_INSERT dbo.Workouts OFF;
	END;

	IF EXISTS (SELECT 1 FROM dbo.Workouts WHERE Id = 2002)
		UPDATE dbo.Workouts SET Title = N'Home Strength Circuit', Description = N'A practical bodyweight circuit for home training.', Difficulty = N'Intermediate', EstimatedDurationMinutes = 25 WHERE Id = 2002;
	ELSE
	BEGIN
		SET IDENTITY_INSERT dbo.Workouts ON;
		INSERT INTO dbo.Workouts (Id, Title, Description, Difficulty, EstimatedDurationMinutes) VALUES (2002, N'Home Strength Circuit', N'A practical bodyweight circuit for home training.', N'Intermediate', 25);
		SET IDENTITY_INSERT dbo.Workouts OFF;
	END;

	/* Workout exercise entries */
	IF NOT EXISTS (SELECT 1 FROM dbo.WorkoutExercises WHERE Id = 3001)
	BEGIN
		SET IDENTITY_INSERT dbo.WorkoutExercises ON;
		INSERT INTO dbo.WorkoutExercises (Id, WorkoutId, ExerciseId, OrderIndex, Sets, Reps, DurationSeconds, RestTimeSeconds) VALUES (3001, 2001, 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 1, 3, 10, NULL, 60);
		SET IDENTITY_INSERT dbo.WorkoutExercises OFF;
	END;
	IF NOT EXISTS (SELECT 1 FROM dbo.WorkoutExercises WHERE Id = 3002)
	BEGIN
		SET IDENTITY_INSERT dbo.WorkoutExercises ON;
		INSERT INTO dbo.WorkoutExercises (Id, WorkoutId, ExerciseId, OrderIndex, Sets, Reps, DurationSeconds, RestTimeSeconds) VALUES (3002, 2001, 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 2, 3, 12, NULL, 45);
		SET IDENTITY_INSERT dbo.WorkoutExercises OFF;
	END;
	IF NOT EXISTS (SELECT 1 FROM dbo.WorkoutExercises WHERE Id = 3003)
	BEGIN
		SET IDENTITY_INSERT dbo.WorkoutExercises ON;
		INSERT INTO dbo.WorkoutExercises (Id, WorkoutId, ExerciseId, OrderIndex, Sets, Reps, DurationSeconds, RestTimeSeconds) VALUES (3003, 2002, 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 1, 4, 10, NULL, 30);
		SET IDENTITY_INSERT dbo.WorkoutExercises OFF;
	END;

	/* Program schedule entries */
	IF NOT EXISTS (SELECT 1 FROM dbo.ProgramWorkouts WHERE Id = 4001)
	BEGIN
		SET IDENTITY_INSERT dbo.ProgramWorkouts ON;
		INSERT INTO dbo.ProgramWorkouts (Id, ProgramId, WorkoutId, WeekNumber, DayNumber) VALUES (4001, 1001, 2001, 1, 1);
		SET IDENTITY_INSERT dbo.ProgramWorkouts OFF;
	END;
	IF NOT EXISTS (SELECT 1 FROM dbo.ProgramWorkouts WHERE Id = 4002)
	BEGIN
		SET IDENTITY_INSERT dbo.ProgramWorkouts ON;
		INSERT INTO dbo.ProgramWorkouts (Id, ProgramId, WorkoutId, WeekNumber, DayNumber) VALUES (4002, 1002, 2002, 1, 1);
		SET IDENTITY_INSERT dbo.ProgramWorkouts OFF;
	END;

	/* User enrollments and sessions */
	IF NOT EXISTS (SELECT 1 FROM dbo.UserTrainingPrograms WHERE Id = 5001)
	BEGIN
		SET IDENTITY_INSERT dbo.UserTrainingPrograms ON;
		INSERT INTO dbo.UserTrainingPrograms (Id, UserId, ProgramId, Status, WarningsConfirmed, StartedAtUtc, CompletedAtUtc, StoppedAtUtc) VALUES (5001, '11111111-1111-1111-1111-111111111111', 1001, 1, 1, DATEADD(day, -7, @Now), NULL, NULL);
		SET IDENTITY_INSERT dbo.UserTrainingPrograms OFF;
	END;
	IF NOT EXISTS (SELECT 1 FROM dbo.UserTrainingPrograms WHERE Id = 5002)
	BEGIN
		SET IDENTITY_INSERT dbo.UserTrainingPrograms ON;
		INSERT INTO dbo.UserTrainingPrograms (Id, UserId, ProgramId, Status, WarningsConfirmed, StartedAtUtc, CompletedAtUtc, StoppedAtUtc) VALUES (5002, '22222222-2222-2222-2222-222222222222', 1002, 2, 1, DATEADD(day, -30, @Now), DATEADD(day, -2, @Now), NULL);
		SET IDENTITY_INSERT dbo.UserTrainingPrograms OFF;
	END;

	IF NOT EXISTS (SELECT 1 FROM dbo.WorkoutSessions WHERE Id = 6001)
	BEGIN
		SET IDENTITY_INSERT dbo.WorkoutSessions ON;
		INSERT INTO dbo.WorkoutSessions (Id, UserId, UserProgramId, ProgramWorkoutId, Status, StartedAtUtc, CompletedAtUtc, CanceledAtUtc) VALUES (6001, '11111111-1111-1111-1111-111111111111', 5001, 4001, 2, DATEADD(day, -6, @Now), DATEADD(minute, 28, DATEADD(day, -6, @Now)), NULL);
		SET IDENTITY_INSERT dbo.WorkoutSessions OFF;
	END;
	IF NOT EXISTS (SELECT 1 FROM dbo.WorkoutSessions WHERE Id = 6002)
	BEGIN
		SET IDENTITY_INSERT dbo.WorkoutSessions ON;
		INSERT INTO dbo.WorkoutSessions (Id, UserId, UserProgramId, ProgramWorkoutId, Status, StartedAtUtc, CompletedAtUtc, CanceledAtUtc) VALUES (6002, '22222222-2222-2222-2222-222222222222', 5002, 4002, 2, DATEADD(day, -3, @Now), DATEADD(minute, 24, DATEADD(day, -3, @Now)), NULL);
		SET IDENTITY_INSERT dbo.WorkoutSessions OFF;
	END;

	COMMIT TRANSACTION;
	PRINT 'TrainingService and Identity demo data seeded successfully.';
END TRY
BEGIN CATCH
	IF XACT_STATE() <> 0
		ROLLBACK TRANSACTION;
	THROW;
END CATCH;
