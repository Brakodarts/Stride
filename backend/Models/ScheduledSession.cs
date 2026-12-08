using System.ComponentModel.DataAnnotations;

namespace Stride.Models;

public class ScheduledSession
{
    [Key]
    public int Id { get; set; }

    public DateOnly ScheduledDate { get; set; }

    [Range(1, 1440)]
    public int DurationMinutes { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Pending;

    public DateTime? CompletedAt { get; set; }

    // Ownership & Skill link
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}
