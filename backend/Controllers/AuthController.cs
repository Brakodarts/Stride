using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stride.DTOs;
using Stride.Models;
using Stride.Services;

namespace Stride.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    StrideDbContext db,
    ISchedulingService schedulingService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            return Conflict(new { message = "An account with this email already exists." });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            Name = request.Name,
            WeekdayAvailableMinutes = 60,
            WeekendAvailableMinutes = 90,
            WeekendsAvailable = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        var (token, expiresAt) = tokenService.CreateToken(user);
        return Ok(new AuthResponse(token, expiresAt, user.Id, user.Name, user.Email!));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var (token, expiresAt) = tokenService.CreateToken(user);
        return Ok(new AuthResponse(token, expiresAt, user.Id, user.Name, user.Email!));
    }

    /// <summary>
    /// Creates an isolated guest account pre-seeded with varied sample skills and a 7-day plan
    /// so visitors or testers can explore the app immediately without registering.
    /// </summary>
    [HttpPost("guest")]
    public async Task<ActionResult<AuthResponse>> GuestLogin(CancellationToken cancellationToken)
    {
        var guestSuffix = Guid.NewGuid().ToString("N")[..8];
        var guestEmail = $"guest_{guestSuffix}@stride.local";

        var guest = new ApplicationUser
        {
            UserName = guestEmail,
            Email = guestEmail,
            Name = "Guest Learner",
            IsGuest = true,
            WeekdayAvailableMinutes = 120,
            WeekendAvailableMinutes = 150,
            WeekendsAvailable = true
        };

        var result = await userManager.CreateAsync(guest);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        var now = DateTime.UtcNow;
        var sampleSkills = new List<Skill>
        {
            new()
            {
                UserId = guest.Id,
                Name = "Guitar Fingerpicking",
                Priority = PriorityLevel.Core,
                MinutesInvested = 240,
                LastPracticed = now.AddDays(-1)
            },
            new()
            {
                UserId = guest.Id,
                Name = "Spanish Conversation",
                Priority = PriorityLevel.Builder,
                MinutesInvested = 150,
                LastPracticed = now.AddDays(-3)
            },
            new()
            {
                UserId = guest.Id,
                Name = "3D Modeling (Blender)",
                Priority = PriorityLevel.Builder,
                MinutesInvested = 90,
                LastPracticed = now.AddDays(-2)
            },
            new()
            {
                UserId = guest.Id,
                Name = "TypeScript & React",
                Priority = PriorityLevel.Maintainer,
                MinutesInvested = 420,
                LastPracticed = now.AddDays(-4)
            }
        };

        db.Skills.AddRange(sampleSkills);
        await db.SaveChangesAsync(cancellationToken);

        await schedulingService.GenerateWeeklyPlanAsync(guest.Id, cancellationToken: cancellationToken);

        var (token, expiresAt) = tokenService.CreateToken(guest);
        return Ok(new AuthResponse(token, expiresAt, guest.Id, guest.Name, guest.Email!));
    }
}
