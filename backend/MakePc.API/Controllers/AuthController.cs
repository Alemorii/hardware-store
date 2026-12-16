using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MakePc.Entities.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MakePc.API.Controllers;

/// <summary>
/// Endpoints de autenticación con ASP.NET Core Identity y JWT en cookie httpOnly.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<IdentityUser> userManager,
    IConfiguration configuration,
    IWebHostEnvironment environment) : ApiControllerBase
{
    public const string CookieName = "makepc_token";

    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterInputDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return ProblemResult(StatusCodes.Status409Conflict, "Usuario existente", "Ya existe una cuenta registrada con ese email.");
        }

        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errores = string.Join(" ", result.Errors.Select(e => e.Description));
            return ProblemResult(StatusCodes.Status400BadRequest, "Error al registrar usuario", errores);
        }

        var userDto = new UserDto(user.Id, user.Email!, user.UserName!);
        return CreatedAtAction(nameof(Me), userDto);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginInputDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
        {
            return ProblemResult(StatusCodes.Status401Unauthorized, "Credenciales inválidas", "Email o contraseña incorrectos.");
        }

        var token = GenerateJwtToken(user);
        Response.Cookies.Append(CookieName, token, BuildCookieOptions());

        return Ok(new UserDto(user.Id, user.Email ?? string.Empty, user.UserName ?? string.Empty));
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(CookieName, BuildCookieOptions());
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new UserDto(user.Id, user.Email ?? string.Empty, user.UserName ?? string.Empty));
    }

    private string GenerateJwtToken(IdentityUser user)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta configurar 'Jwt:Key'.");
        var issuer = configuration["Jwt:Issuer"] ?? "MakePc.API";
        var audience = configuration["Jwt:Audience"] ?? "MakePc.Frontend";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private CookieOptions BuildCookieOptions() => new()
    {
        HttpOnly = true,
        Secure = !environment.IsDevelopment(),
        SameSite = environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
        Expires = DateTimeOffset.UtcNow.AddDays(7)
    };
}
