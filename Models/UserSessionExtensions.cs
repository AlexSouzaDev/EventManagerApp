namespace EventManagerApp.Models;

/// <summary>Extension helpers for UserSession.</summary>
public static class UserSessionExtensions
{
    /// <summary>Returns just the first name from the full name string.</summary>
    public static string FirstName(this UserSession session)
        => session.FullName.Split(' ').FirstOrDefault() ?? session.FullName;
}
