using System.ComponentModel.DataAnnotations;

namespace Stride.DTOs;

public record ProfileResponse(
    string UserId,
    string Name,
    string Email,
    int Age,
    int WeekdayAvailableMinutes,
    int WeekendAvailableMinutes,
    bool HolidaysAvailable,
    bool WeekendsAvailable,
    Dictionary<DayOfWeek, int>? CustomDailyMinutes);

public record UpdateProfileRequest(
    [Required, MaxLength(100)] string Name,
    [Range(5, 120)] int Age,
    [Range(0, 1440)] int WeekdayAvailableMinutes,
    [Range(0, 1440)] int WeekendAvailableMinutes,
    bool HolidaysAvailable,
    bool WeekendsAvailable,
    Dictionary<DayOfWeek, int>? CustomDailyMinutes);
