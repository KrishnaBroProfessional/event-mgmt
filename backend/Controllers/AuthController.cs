using System.Security.Claims;
using EventMgmt.Api.Data;
using EventMgmt.Api.DTOs;
using EventMgmt.Api.Models;
using EventMgmt.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMgmt.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(
    AppDbContext db,
    ITokenService tokenService,
    PasswordService passwordService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Username and password are required.");
        }

        var existing = await db.Users.AnyAsync(x => x.Username == username);
        if (existing)
        {
            return Conflict("Username already exists.");
        }

        var role = NormalizeRole(request.Role);
        var user = new User
        {
            Username = username,
            PasswordHash = passwordService.HashPassword(request.Password),
            Role = role
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = tokenService.CreateToken(user);
        return Ok(new AuthResponse(token, user.Username, user.Role));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(x => x.Username == username);
        if (user is null || !passwordService.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid credentials.");
        }

        var token = tokenService.CreateToken(user);
        return Ok(new AuthResponse(token, user.Username, user.Role));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult> UpdateProfile(ProfileUpdateRequest request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await db.Users.FirstOrDefaultAsync(x => x.UserId == userId);
        if (user is null)
        {
            return NotFound();
        }

        var normalizedUsername = request.Username.Trim().ToLowerInvariant();
        if (normalizedUsername != user.Username)
        {
            var taken = await db.Users.AnyAsync(x => x.Username == normalizedUsername && x.UserId != userId);
            if (taken)
            {
                return Conflict("Username already exists.");
            }
            user.Username = normalizedUsername;
        }

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = passwordService.HashPassword(request.Password);
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    private static string NormalizeRole(string role)
    {
        return role.Trim().ToLowerInvariant() switch
        {
            "admin" => "Admin",
            "organizer" => "Organizer",
            _ => "Attendee"
        };
    }
}
