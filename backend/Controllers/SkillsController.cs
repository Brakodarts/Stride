using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stride.DTOs;
using Stride.Models;
using Stride.Services;

namespace Stride.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SkillsController(StrideDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SkillResponse>>> GetSkills(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var skills = await db.Skills
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Priority)
            .ThenBy(s => s.Name)
            .Select(s => new SkillResponse(
                s.Id,
                s.Name,
                s.Priority,
                s.UrgencyLevel,
                s.LastPracticed,
                s.MinutesInvested,
                s.MinutesDebt))
            .ToListAsync(cancellationToken);

        return Ok(skills);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SkillResponse>> GetSkill(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var skill = await db.Skills
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);

        if (skill is null) return NotFound();

        return Ok(MapToResponse(skill));
    }

    [HttpPost]
    public async Task<ActionResult<SkillResponse>> CreateSkill(CreateSkillRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        bool duplicate = await db.Skills
            .AnyAsync(s => s.UserId == userId && s.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

        if (duplicate)
        {
            return Conflict(new { message = "A skill with this name already exists." });
        }

        var skill = new Skill
        {
            UserId = userId,
            Name = request.Name.Trim(),
            Priority = request.Priority,
            UrgencyLevel = request.UrgencyLevel
        };

        db.Skills.Add(skill);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetSkill), new { id = skill.Id }, MapToResponse(skill));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SkillResponse>> UpdateSkill(int id, UpdateSkillRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var skill = await db.Skills.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);
        if (skill is null) return NotFound();

        skill.Name = request.Name.Trim();
        skill.Priority = request.Priority;
        skill.UrgencyLevel = request.UrgencyLevel;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(MapToResponse(skill));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSkill(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var skill = await db.Skills.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);
        if (skill is null) return NotFound();

        db.Skills.Remove(skill);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static SkillResponse MapToResponse(Skill s) =>
        new(s.Id, s.Name, s.Priority, s.UrgencyLevel, s.LastPracticed, s.MinutesInvested, s.MinutesDebt);
}
