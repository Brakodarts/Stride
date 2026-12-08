using Stride.Models;

namespace Stride.DTOs;

public record GenerateScheduleRequest(
    DateOnly? StartDate = null,
    Dictionary<DateOnly, int>? DayOverrides = null);

public record ScheduledSessionResponse(
    int Id,
    int SkillId,
    string SkillName,
    PriorityLevel SkillPriority,
    DateOnly ScheduledDate,
    int DurationMinutes,
    SessionStatus Status,
    DateTime? CompletedAt);
