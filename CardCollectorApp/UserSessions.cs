namespace CardCollectorApp;

public static class UserSession
{
    public static string? UserId { get; set; }
    public static string? Username { get; set; }

    public static bool IsLoggedIn => !string.IsNullOrWhiteSpace(UserId);

    public static void Clear()
    {
        UserId = null;
        Username = null;
        SecureStorage.Default.Remove(LoginPage.TokenStorageKey);
    }
}