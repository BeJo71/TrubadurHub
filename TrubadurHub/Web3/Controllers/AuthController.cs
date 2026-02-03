using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web3.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly SignInManager<IdentityUser> _signIn;

    public AuthController(SignInManager<IdentityUser> signIn) => _signIn = signIn;

    public sealed record LoginDto(string Email, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _signIn.PasswordSignInAsync(dto.Email, dto.Password, true, false);
        return result.Succeeded ? Ok(new { ok = true }) : Unauthorized(new { ok = false });
    }

    
    [HttpPost("login-redirect")]
    public async Task<IActionResult> LoginRedirect([FromForm] string email, [FromForm] string password, [FromQuery] string? returnUrl = null)
    {
        var result = await _signIn.PasswordSignInAsync(email, password, true, false);
        if (!result.Succeeded)
            return Redirect("/login?error=1");

        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            returnUrl = "/admin";

        return Redirect(returnUrl);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return Ok(new { ok = true });
    }

    [HttpPost("logout-redirect")]
    public async Task<IActionResult> LogoutRedirect([FromQuery] string? returnUrl = "/")
    {
        await _signIn.SignOutAsync();
        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            returnUrl = "/";
        return Redirect(returnUrl);
    }
}

