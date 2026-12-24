namespace PoultryMonitoringSystem.Core.Constants;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string FarmAdmin = "FarmAdmin";

    public static readonly IReadOnlyList<string> All = [Admin, FarmAdmin];
}