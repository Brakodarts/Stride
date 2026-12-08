using System.ComponentModel.DataAnnotations;

namespace Stride.Models;

public class Skill
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public PriorityLevel Priority { get; set; }
    public int UrgencyLevel { get; set; }
    public DateTime? LastPracticed { get; set; }
    public int MinutesInvested { get; set; }
    public int MinutesDebt { get; set; }

    // Ownership
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    // Scheduled practice sessions for this skill
    public List<ScheduledSession> ScheduledSessions { get; set; } = new();
}
