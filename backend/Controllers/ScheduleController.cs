using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stride.DTOs;
using Stride.Services;

namespace Stride.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ScheduleController(
    ISchedulingService schedulingService,
    StrideDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ScheduledSessionResponse>>> GetSchedule(
        [FromQuery] DateOnly? startDate = null,
        [FromQuery] int days = 7,
        CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var start = startDate ?? DateOnly.FromDateTime(DateTime.Today);
        var end = start.AddDays(Math.Clamp(days, 1, 31) - 1);

        var sessions = await db.ScheduledSessions
            .AsNoTracking()
            .Include(ss => ss.Skill)
            .Where(ss => ss.UserId == userId && ss.ScheduledDate >= start && ss.ScheduledDate <= end)
            .OrderBy(ss => ss.ScheduledDate)
            .ThenByDescending(ss => ss.DurationMinutes)
            .Select(ss => new ScheduledSessionResponse(
                ss.Id,
                ss.SkillId,
                ss.Skill.Name,
                ss.Skill.Priority,
                ss.ScheduledDate,
                ss.DurationMinutes,
                ss.Status,
                ss.CompletedAt))
            .ToListAsync(cancellationToken);

        return Ok(sessions);
    }

    [HttpPost("generate")]
    public async Task<ActionResult<List<ScheduledSessionResponse>>> GenerateWeeklyPlan(
        [FromBody] GenerateScheduleRequest? request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var generated = await schedulingService.GenerateWeeklyPlanAsync(
            userId,
            request?.StartDate,
            request?.DayOverrides,
            cancellationToken);

        var start = request?.StartDate ?? DateOnly.FromDateTime(DateTime.Today);
        var end = start.AddDays(6);

        var response = await db.ScheduledSessions
            .AsNoTracking()
            .Include(ss => ss.Skill)
            .Where(ss => ss.UserId == userId && ss.ScheduledDate >= start && ss.ScheduledDate <= end)
            .OrderBy(ss => ss.ScheduledDate)
            .ThenByDescending(ss => ss.DurationMinutes)
            .Select(ss => new ScheduledSessionResponse(
                ss.Id,
                ss.SkillId,
                ss.Skill.Name,
                ss.Skill.Priority,
                ss.ScheduledDate,
                ss.DurationMinutes,
                ss.Status,
                ss.CompletedAt))
            .ToListAsync(cancellationToken);

        return Ok(response);
    }

    [HttpPost("sessions/{id:int}/complete")]
    public async Task<IActionResult> CompleteSession(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        bool updated = await schedulingService.CompleteSessionAsync(userId, id, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpPost("sessions/{id:int}/postpone")]
    public async Task<IActionResult> PostponeSession(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        bool updated = await schedulingService.PostponeSessionAsync(userId, id, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpGet("analytics/postponements")]
    public async Task<ActionResult<List<DayPostponementStat>>> GetPostponementAnalytics(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var stats = await schedulingService.GetDayOfWeekPostponementStatsAsync(userId, cancellationToken);
        return Ok(stats);
    }
}
