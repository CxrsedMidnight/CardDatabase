namespace CardCollector.Api;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

public class AuthenticationService(UserManager<IdentityUser> userManager, IConfiguration config) : IAuthenticationService
{
    public async Task<AuthResult> RegisterAsync(AuthRequest request)
    {
        string username = request.Username?.Trim() ?? string.Empty;
        string password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return new AuthResult(false, ErrorMessage: "Username and password are required.");
        }

        var user = new IdentityUser
        {
            UserName = username,
            Email = username.Contains('@') ? username : null
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return new AuthResult(false, Errors: result.Errors.Select(e => e.Description));
        }

        string token = GenerateToken(user);
        return new AuthResult(true, Response: new AuthResponse(user.Id, user.UserName ?? username, token));
    }

    public async Task<AuthResult> LoginAsync(AuthRequest request)
    {
        string username = request.Username?.Trim() ?? string.Empty;
        string password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return new AuthResult(false);
        }

        var user = username.Contains('@')
            ? await userManager.FindByEmailAsync(username)
            : await userManager.FindByNameAsync(username);

        if (user is null)
        {
            return new AuthResult(false);
        }

        bool validPassword = await userManager.CheckPasswordAsync(user, password);
        if (!validPassword)
        {
            return new AuthResult(false);
        }

        string token = GenerateToken(user);
        return new AuthResult(true, Response: new AuthResponse(user.Id, user.UserName ?? username, token));
    }

    private string GenerateToken(IdentityUser user)
    {
        string secret = config["Jwt:Key"] ?? "een-heel-lang-geheim-voor-testen-minstens-32-tekens!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName ?? "")
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}