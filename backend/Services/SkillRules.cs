using Stride.Models;

namespace Stride.Services;

public static class SkillRules
{
    /// <summary>
    /// Ideal single-block duration (minutes) aligned with deliberate practice focus windows (45-90 min).
    /// </summary>
    public static int GetIdealSessionLength(PriorityLevel priority) => priority switch
    {
        PriorityLevel.Core => 60,
        PriorityLevel.Builder => 45,
        PriorityLevel.Maintainer => 20,
        _ => 20
    };

    /// <summary>
    /// Minimum duration (minutes) required for meaningful practice.
    /// </summary>
    public static int GetSurvivalMinimum(PriorityLevel priority) => priority switch
    {
        PriorityLevel.Core => 25,
        PriorityLevel.Builder => 20,
        PriorityLevel.Maintainer => 15,
        _ => 15
    };

    /// <summary>
    /// Maximum single-session duration (minutes) to respect ultradian focus limits (~90 min).
    /// </summary>
    public static int GetSessionMax(PriorityLevel priority) => priority switch
    {
        PriorityLevel.Core => 90,
        PriorityLevel.Builder => 60,
        PriorityLevel.Maintainer => 30,
        _ => 45
    };

    /// <summary>
    /// Target spacing interval (days) between sessions based on Cepeda et al. distributed practice.
    /// </summary>
    public static int GetTargetSpacingDays(PriorityLevel priority) => priority switch
    {
        PriorityLevel.Core => 1,
        PriorityLevel.Builder => 2,
        PriorityLevel.Maintainer => 3,
        _ => 3
    };

    /// <summary>
    /// Base priority multiplier used in daily urgency scoring.
    /// </summary>
    public static double GetPriorityWeight(PriorityLevel priority) => priority switch
    {
        PriorityLevel.Core => 3.0,
        PriorityLevel.Builder => 2.0,
        PriorityLevel.Maintainer => 1.0,
        _ => 1.0
    };
}
