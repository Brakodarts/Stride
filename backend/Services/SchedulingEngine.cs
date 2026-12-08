using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Stride.Models;

namespace Stride.Services;

public class SchedulingEngine(StrideDbContext db) : ISchedulingService
{
    private const double HighFrictionThreshold = 0.50;
    private const int MinHistoryForFriction = 3;
    private const double MaxDebtBonus = 3.0;

    /// <summary>
    /// Generates and persists a 7-day practice schedule for a user starting at <paramref name="startDate"/> (defaults to today).
    /// Replaces any existing future Pending sessions while preserving Completed and Postponed history.
    /// </summary>
    public async Task<List<ScheduledSession>> GenerateWeeklyPlanAsync(
        string userId,
        DateOnly? startDate = null,
        IReadOnlyDictionary<DateOnly, int>? dayOverrides = null,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null) return new List<ScheduledSession>();

        var skills = await db.Skills
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .ToListAsync(cancellationToken);

        if (skills.Count == 0) return new List<ScheduledSession>();

        var start = startDate ?? DateOnly.FromDateTime(DateTime.Today);

        // Remove only future Pending sessions so Completed/Postponed history is preserved
        var stalePending = await db.ScheduledSessions
            .Where(ss => ss.UserId == userId && ss.ScheduledDate >= start && ss.Status == SessionStatus.Pending)
            .ToListAsync(cancellationToken);

        if (stalePending.Count > 0)
        {
            db.ScheduledSessions.RemoveRange(stalePending);
        }

        // Compute day-of-week postponement rates to adapt load on high-friction days
        var frictionByDay = await GetFrictionLookupAsync(userId, cancellationToken);

        // Simulate LastPracticed across the 7-day planning window
        var simLastPracticed = skills.ToDictionary(
            s => s.Id,
            s => s.LastPracticed.HasValue ? DateOnly.FromDateTime(s.LastPracticed.Value) : (DateOnly?)null);

        // Parse optional recurring day-of-week overrides once for the 7-day loop
        var recurringOverrides = ParseRecurringDayOverrides(user.CustomDailyMinutesJson);

        var generated = new List<ScheduledSession>();

        for (int offset = 0; offset < 7; offset++)
        {
            var date = start.AddDays(offset);
            int dayBudget = GetDayBudget(user, date, recurringOverrides, dayOverrides);

            if (dayBudget <= 0) continue;

            bool isHighFrictionDay = frictionByDay.TryGetValue(date.DayOfWeek, out var rate) && rate >= HighFrictionThreshold;
            var daySessions = PlanSingleDay(userId, date, dayBudget, isHighFrictionDay, skills, simLastPracticed);
            generated.AddRange(daySessions);
        }

        if (generated.Count > 0)
        {
            await db.ScheduledSessions.AddRangeAsync(generated, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
        return generated;
    }

    /// <summary>
    /// Marks a scheduled session as Completed, records the completion timestamp,
    /// updates the skill's LastPracticed/MinutesInvested, and pays down any accumulated MinutesDebt.
    /// </summary>
    public async Task<bool> CompleteSessionAsync(string userId, int sessionId, CancellationToken cancellationToken = default)
    {
        var session = await db.ScheduledSessions
            .Include(ss => ss.Skill)
            .FirstOrDefaultAsync(ss => ss.Id == sessionId && ss.UserId == userId, cancellationToken);

        if (session is null || session.Status == SessionStatus.Completed) return false;

        session.Status = SessionStatus.Completed;
        session.CompletedAt = DateTime.UtcNow;

        session.Skill.LastPracticed = DateTime.UtcNow;
        session.Skill.MinutesInvested += session.DurationMinutes;
        session.Skill.MinutesDebt = Math.Max(0, session.Skill.MinutesDebt - session.DurationMinutes);

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Marks a Pending session as Postponed and adds its duration to the skill's MinutesDebt
    /// so future schedules prioritize recovering the missed practice time.
    /// </summary>
    public async Task<bool> PostponeSessionAsync(string userId, int sessionId, CancellationToken cancellationToken = default)
    {
        var session = await db.ScheduledSessions
            .Include(ss => ss.Skill)
            .FirstOrDefaultAsync(ss => ss.Id == sessionId && ss.UserId == userId, cancellationToken);

        if (session is null || session.Status != SessionStatus.Pending) return false;

        session.Status = SessionStatus.Postponed;
        session.Skill.MinutesDebt += session.DurationMinutes;

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Aggregates past Completed and Postponed sessions by day of week so the user and engine
    /// can see which days have the highest postponement rates.
    /// </summary>
    public async Task<List<DayPostponementStat>> GetDayOfWeekPostponementStatsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var pastSessions = await db.ScheduledSessions
            .AsNoTracking()
            .Where(ss => ss.UserId == userId && ss.Status != SessionStatus.Pending)
            .Select(ss => new { ss.ScheduledDate, ss.Status })
            .ToListAsync(cancellationToken);

        return pastSessions
            .GroupBy(ss => ss.ScheduledDate.DayOfWeek)
            .Select(g =>
            {
                int total = g.Count();
                int postponed = g.Count(x => x.Status == SessionStatus.Postponed);
                return new DayPostponementStat(
                    g.Key,
                    total,
                    postponed,
                    total == 0 ? 0.0 : (double)postponed / total);
            })
            .OrderBy(stat => stat.DayOfWeek)
            .ToList();
    }

    /// <summary>
    /// Builds a lookup of days of the week with enough historical data to identify high postponement rates.
    /// </summary>
    private async Task<Dictionary<DayOfWeek, double>> GetFrictionLookupAsync(string userId, CancellationToken cancellationToken)
    {
        var stats = await GetDayOfWeekPostponementStatsAsync(userId, cancellationToken);
        return stats
            .Where(s => s.TotalSessions >= MinHistoryForFriction)
            .ToDictionary(s => s.DayOfWeek, s => s.PostponementRate);
    }

    /// <summary>
    /// Determines how many minutes are available on a specific date, checking:
    /// 1) one-off date overrides, 2) recurring day-of-week overrides, 3) weekday/weekend defaults.
    /// </summary>
    private static int GetDayBudget(
        ApplicationUser user,
        DateOnly date,
        IReadOnlyDictionary<DayOfWeek, int>? recurringOverrides,
        IReadOnlyDictionary<DateOnly, int>? dayOverrides)
    {
        if (dayOverrides is not null && dayOverrides.TryGetValue(date, out int overriddenMinutes))
        {
            return Math.Max(0, overriddenMinutes);
        }

        if (recurringOverrides is not null && recurringOverrides.TryGetValue(date.DayOfWeek, out int recurringMinutes))
        {
            return Math.Max(0, recurringMinutes);
        }

        bool isWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if (isWeekend && !user.WeekendsAvailable)
        {
            return 0;
        }

        return isWeekend ? user.WeekendAvailableMinutes : user.WeekdayAvailableMinutes;
    }

    /// <summary>
    /// Parses the user's optional CustomDailyMinutesJson into a DayOfWeek lookup.
    /// Supports both day names ("Tuesday") and numeric DayOfWeek values ("2").
    /// </summary>
    private static Dictionary<DayOfWeek, int>? ParseRecurringDayOverrides(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;

        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            if (raw is null || raw.Count == 0) return null;

            var result = new Dictionary<DayOfWeek, int>();
            foreach (var (key, minutes) in raw)
            {
                if (Enum.TryParse<DayOfWeek>(key, ignoreCase: true, out var day) && Enum.IsDefined(day))
                {
                    result[day] = Math.Max(0, minutes);
                }
            }
            return result;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Allocates a single day's available minutes across the highest-urgency skills in interleaved blocks,
    /// updating simulated last-practiced dates so subsequent days space sessions out properly.
    /// </summary>
    private static List<ScheduledSession> PlanSingleDay(
        string userId,
        DateOnly date,
        int dayBudget,
        bool isHighFrictionDay,
        List<Skill> skills,
        Dictionary<int, DateOnly?> simLastPracticed)
    {
        var planned = new List<ScheduledSession>();

        var scoredSkills = skills
            .Select(s => new { Skill = s, Score = CalculateUrgency(s, simLastPracticed[s.Id], date, isHighFrictionDay) })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ToList();

        int remainingBudget = dayBudget;
        int remainingSkills = scoredSkills.Count;

        foreach (var item in scoredSkills)
        {
            var skill = item.Skill;
            int minDuration = SkillRules.GetSurvivalMinimum(skill.Priority);
            if (remainingBudget < minDuration)
            {
                remainingSkills--;
                continue;
            }

            int ideal = SkillRules.GetIdealSessionLength(skill.Priority);
            int max = SkillRules.GetSessionMax(skill.Priority);

            // On historically high-friction days, cap sessions to ideal length to keep completion easy
            if (isHighFrictionDay)
            {
                max = Math.Min(max, ideal);
            }

            int fairShare = remainingSkills > 0 ? remainingBudget / remainingSkills : remainingBudget;
            int duration = Math.Clamp(Math.Max(ideal, fairShare), minDuration, max);
            duration = Math.Min(duration, remainingBudget);

            // Round to nearest 5 minutes when possible while respecting survival minimum
            duration = Math.Max(minDuration, (duration / 5) * 5);
            duration = Math.Min(duration, remainingBudget);

            planned.Add(new ScheduledSession
            {
                UserId = userId,
                SkillId = skill.Id,
                ScheduledDate = date,
                DurationMinutes = duration,
                Status = SessionStatus.Pending
            });

            simLastPracticed[skill.Id] = date;
            remainingBudget -= duration;
            remainingSkills--;
        }

        return planned;
    }

    /// <summary>
    /// Calculates how urgent a skill is to practice on <paramref name="targetDate"/> based on its priority weight,
    /// how overdue it is relative to its target spacing gap, and its capped MinutesDebt.
    /// </summary>
    public static double CalculateUrgency(
        Skill skill,
        DateOnly? effectiveLastPracticed,
        DateOnly targetDate,
        bool isHighFrictionDay = false)
    {
        int targetGap = SkillRules.GetTargetSpacingDays(skill.Priority);
        int daysSince = effectiveLastPracticed.HasValue
            ? Math.Max(0, targetDate.DayNumber - effectiveLastPracticed.Value.DayNumber)
            : targetGap * 2; // Never practiced yet: high initial priority

        // Spacing gate: don't force Maintainer skills daily when they aren't due yet
        if (skill.Priority == PriorityLevel.Maintainer && daysSince < targetGap && skill.MinutesDebt == 0)
        {
            return 0;
        }

        double stalenessRatio = (double)daysSince / targetGap;
        double priorityWeight = SkillRules.GetPriorityWeight(skill.Priority);
        double debtBonus = Math.Min(skill.MinutesDebt * 0.05, MaxDebtBonus);

        double score = (priorityWeight * stalenessRatio) + debtBonus;

        // On high-friction days, slightly favor lighter Maintainer/Builder sessions
        if (isHighFrictionDay && skill.Priority == PriorityLevel.Core)
        {
            score *= 0.80;
        }

        return score;
    }
}
