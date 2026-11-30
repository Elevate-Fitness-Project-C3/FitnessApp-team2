namespace NutritionService.Common;

/// <summary>
/// Shared role name constants used for authorization policy configuration.
/// These values must match the role claims emitted by IdentityService.
/// </summary>
public static class RoleNames
{
    public const string User  = "User";
    public const string Admin = "Admin";
}
