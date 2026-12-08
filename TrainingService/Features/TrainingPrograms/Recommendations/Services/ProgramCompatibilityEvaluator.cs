using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Enums;
using TrainingService.Features.TrainingPrograms.Recommendations.Exceptions;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Services;

public static class ProgramCompatibilityEvaluator
{
    public static UserRecommendationCriteriaDto ValidateOnboarding(UserFitnessPreferencesDto? preferences)
    {
        if (preferences is null)
        {
            throw new IncompleteOnboardingException(
                "Please complete your fitness profile onboarding (primary goal, training experience level, and available days per week) before requesting program recommendations.",
                ["PrimaryFitnessGoal", "TrainingExperienceLevel", "AvailableDaysPerWeek"]);
        }

        var missingFields = new List<string>();

        if (preferences.PrimaryFitnessGoal is null || !Enum.IsDefined(preferences.PrimaryFitnessGoal.Value))
        {
            missingFields.Add(nameof(preferences.PrimaryFitnessGoal));
        }

        if (preferences.TrainingExperienceLevel is null || !Enum.IsDefined(preferences.TrainingExperienceLevel.Value))
        {
            missingFields.Add(nameof(preferences.TrainingExperienceLevel));
        }

        if (preferences.AvailableDaysPerWeek is null or < 1 or > 7)
        {
            missingFields.Add(nameof(preferences.AvailableDaysPerWeek));
        }

        if (preferences.OnboardingStatus != ProfileOnboardingStatus.Completed || missingFields.Count > 0)
        {
            var statusNote = preferences.OnboardingStatus != ProfileOnboardingStatus.Completed
                ? $"Current onboarding status is '{preferences.OnboardingStatus}'."
                : "Required profile preferences are missing.";

            throw new IncompleteOnboardingException(
                $"Fitness onboarding is incomplete. {statusNote} Please complete your primary goal, training experience level, and available days per week to receive personalized recommendations.",
                missingFields);
        }

        return new UserRecommendationCriteriaDto(
            preferences.PrimaryFitnessGoal!.Value.ToString(),
            preferences.TrainingExperienceLevel!.Value.ToString(),
            preferences.AvailableDaysPerWeek!.Value);
    }

    public static ProgramCompatibilityResult Evaluate(
        string? programGoal,
        string? programLevel,
        int programDaysPerWeek,
        UserFitnessPreferencesDto? preferences)
    {
        var criteria = ValidateOnboarding(preferences);
        var userGoal = Enum.Parse<ProfileFitnessGoal>(criteria.PrimaryGoal, ignoreCase: true);
        var userLevel = Enum.Parse<ProfileExperienceLevel>(criteria.ExperienceLevel, ignoreCase: true);
        var userDays = criteria.AvailableDaysPerWeek;

        return EvaluateCore(
            programGoal,
            programLevel,
            programDaysPerWeek,
            userGoal,
            userLevel,
            userDays);
    }

    internal static ProgramCompatibilityResult EvaluateCore(
        string? programGoal,
        string? programLevel,
        int programDaysPerWeek,
        ProfileFitnessGoal userGoal,
        ProfileExperienceLevel userLevel,
        int userDays)
    {
        var concerns = new List<string>();

        // 1. PrimaryGoal check
        var parsedGoal = NormalizeGoal(programGoal);
        var goalMatches = parsedGoal.HasValue && parsedGoal.Value == userGoal;
        if (!goalMatches)
        {
            concerns.Add($"This program targets '{programGoal}' rather than your primary goal of '{userGoal}'.");
        }

        // 2. TrainingExperienceLevel check
        var parsedLevel = NormalizeLevel(programLevel);
        int levelPenalty;
        if (!parsedLevel.HasValue)
        {
            concerns.Add($"This program's level '{programLevel}' could not be matched to your '{userLevel}' experience level.");
            levelPenalty = 50;
        }
        else if ((int)parsedLevel.Value > (int)userLevel)
        {
            concerns.Add($"This program requires '{parsedLevel.Value}' experience, which is higher than your current '{userLevel}' level.");
            levelPenalty = ((int)parsedLevel.Value - (int)userLevel) * 10;
        }
        else
        {
            // Compatible level: exact match (0) ranks ahead of lower-difficulty match (1 or 2)
            levelPenalty = (int)userLevel - (int)parsedLevel.Value;
        }

        // 3. AvailableDaysPerWeek check
        int daysPenalty;
        if (programDaysPerWeek > userDays)
        {
            concerns.Add($"This program requires {programDaysPerWeek} days per week, which exceeds your {userDays} available days per week.");
            daysPenalty = (programDaysPerWeek - userDays) * 10;
        }
        else
        {
            // Compatible schedule: closer day count ranks ahead of fewer days
            daysPenalty = userDays - programDaysPerWeek;
        }

        return new ProgramCompatibilityResult(
            IsCompatible: concerns.Count == 0,
            GoalMatches: goalMatches,
            LevelPenalty: levelPenalty,
            DaysPenalty: daysPenalty,
            Concerns: concerns);
    }

    internal static ProfileFitnessGoal? NormalizeGoal(string? rawGoal)
    {
        if (string.IsNullOrWhiteSpace(rawGoal))
        {
            return null;
        }

        var normalized = NormalizeToken(rawGoal);
        return normalized switch
        {
            "loseweight" or "weightloss" or "fatloss" or "cut" or "cutting" => ProfileFitnessGoal.LoseWeight,
            "buildmuscle" or "musclegain" or "hypertrophy" or "strength" or "bulk" or "bulking" => ProfileFitnessGoal.BuildMuscle,
            "improvefitness" or "generalfitness" or "fitness" or "endurance" or "conditioning" or "cardio" => ProfileFitnessGoal.ImproveFitness,
            "maintainweight" or "maintain" or "maintenance" or "recomp" => ProfileFitnessGoal.MaintainWeight,
            _ => null
        };
    }

    internal static ProfileExperienceLevel? NormalizeLevel(string? rawLevel)
    {
        if (string.IsNullOrWhiteSpace(rawLevel))
        {
            return null;
        }

        var normalized = NormalizeToken(rawLevel);
        return normalized switch
        {
            "beginner" or "novice" or "entry" or "1" => ProfileExperienceLevel.Beginner,
            "intermediate" or "2" => ProfileExperienceLevel.Intermediate,
            "advanced" or "expert" or "3" => ProfileExperienceLevel.Advanced,
            _ => null
        };
    }

    private static string NormalizeToken(string value)
    {
        return new string(value
            .Trim()
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());
    }
}