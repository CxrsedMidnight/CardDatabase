namespace CardCollector.Api;

public record AuthRequest(string Username, string Password);
public record AuthResponse(string UserId, string Username, string Token);
public record AuthResult(
    bool Succeeded,
    AuthResponse? Response = null,
    string? ErrorMessage = null,
    IEnumerable<string>? Errors = null);

public interface IAuthenticationService
{
    Task<AuthResult> RegisterAsync(AuthRequest request);
    Task<AuthResult> LoginAsync(AuthRequest request);
}