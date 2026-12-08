using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stride.DTOs;
using Stride.Models;

namespace Stride.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProfileController(UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        return Ok(MapToResponse(user));
    }

    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> UpdateProfile(UpdateProfileRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        user.Name = request.Name;
        user.Age = request.Age;
        user.WeekdayAvailableMinutes = request.WeekdayAvailableMinutes;
        user.WeekendAvailableMinutes = request.WeekendAvailableMinutes;
        user.HolidaysAvailable = request.HolidaysAvailable;
        user.WeekendsAvailable = request.WeekendsAvailable;
        user.CustomDailyMinutesJson = request.CustomDailyMinutes is { Count: > 0 }
            ? JsonSerializer.Serialize(request.CustomDailyMinutes)
            : null;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        return Ok(MapToResponse(user));
    }

    private static ProfileResponse MapToResponse(ApplicationUser user)
    {
        Dictionary<DayOfWeek, int>? customDays = null;
        if (!string.IsNullOrWhiteSpace(user.CustomDailyMinutesJson))
        {
            customDays = JsonSerializer.Deserialize<Dictionary<DayOfWeek, int>>(user.CustomDailyMinutesJson);
        }

        return new ProfileResponse(
            user.Id,
            user.Name,
            user.Email ?? string.Empty,
            user.Age,
            user.WeekdayAvailableMinutes,
            user.WeekendAvailableMinutes,
            user.HolidaysAvailable,
            user.WeekendsAvailable,
            customDays);
    }
}
