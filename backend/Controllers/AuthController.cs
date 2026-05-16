using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Monitorim.Api.Data;
using Monitorim.Api.Models;
using Monitorim.Api.Services;

namespace Monitorim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext dbContext, ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(
                u => u.Username == request.Username && u.IsActive,
                ct
            );

        if (user is null || user.Role is null || !PasswordMatches(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Kredencialet nuk jane te sakta." });
        }

        return Ok(tokenService.Generate(user, user.Role.Name));
    }

    private static bool PasswordMatches(string rawPassword, string storedHash)
    {
        if (storedHash.StartsWith("CHANGE_ME_HASH", StringComparison.OrdinalIgnoreCase))
        {
            return rawPassword == "demo123!";
        }

        return BCrypt.Net.BCrypt.Verify(rawPassword, storedHash);
    }
}
