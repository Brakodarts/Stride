using Stride.Models;

namespace Stride.Services;

public record DayPostponementStat(DayOfWeek DayOfWeek, int TotalSessions, int PostponedSessions, double PostponementRate);

public interface ISchedulingService
{
    Task<List<ScheduledSession>> GenerateWeeklyPlanAsync(
        string userId,
        DateOnly? startDate = null,
        IReadOnlyDictionary<DateOnly, int>? dayOverrides = null,
        CancellationToken cancellationToken = default);

    Task<bool> CompleteSessionAsync(string userId, int sessionId, CancellationToken cancellationToken = default);
    Task<bool> PostponeSessionAsync(string userId, int sessionId, CancellationToken cancellationToken = default);
    Task<List<DayPostponementStat>> GetDayOfWeekPostponementStatsAsync(string userId, CancellationToken cancellationToken = default);
}
