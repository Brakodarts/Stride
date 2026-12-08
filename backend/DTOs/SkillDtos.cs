using System.ComponentModel.DataAnnotations;
using Stride.Models;

namespace Stride.DTOs;

public record SkillResponse(
    int Id,
    string Name,
    PriorityLevel Priority,
    int UrgencyLevel,
    DateTime? LastPracticed,
    int MinutesInvested,
    int MinutesDebt);

public record CreateSkillRequest(
    [Required, MaxLength(100)] string Name,
    PriorityLevel Priority,
    [Range(0, 100)] int UrgencyLevel = 0);

public record UpdateSkillRequest(
    [Required, MaxLength(100)] string Name,
    PriorityLevel Priority,
    [Range(0, 100)] int UrgencyLevel);
