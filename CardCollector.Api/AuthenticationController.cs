namespace CardCollector.Api;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthenticationService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRequest request)
    {
        var result = await authService.RegisterAsync(request);
        if (!result.Succeeded)
        {
            if (result.Errors is not null)
            {
                return BadRequest(new { errors = result.Errors });
            }

            return BadRequest(new { message = result.ErrorMessage ?? "Registration failed." });
        }

        return Ok(result.Response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        var result = await authService.LoginAsync(request);
        if (!result.Succeeded || result.Response is null)
        {
            return Unauthorized();
        }

        return Ok(result.Response);
    }
}