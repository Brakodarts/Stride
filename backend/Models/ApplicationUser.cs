using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Stride.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }
    public int WeekdayAvailableMinutes { get; set; }
    public int WeekendAvailableMinutes { get; set; }
    public bool HolidaysAvailable { get; set; }
    public bool WeekendsAvailable { get; set; }
    public bool IsGuest { get; set; }

    // Creation date to control old users
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Optional JSON map of recurring day-of-week overrides (e.g. {"Tuesday": 0, "Saturday": 180}).
    /// Null when using standard weekday/weekend defaults.
    /// </summary>
    public string? CustomDailyMinutesJson { get; set; }

    public List<Skill> Skills { get; set; } = new();
    public List<ScheduledSession> ScheduledSessions { get; set; } = new();
}
