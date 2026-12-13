namespace SkillPledge.Models;

// All project rules in one place. Use them on loaded projects (in memory, not in EF queries).
// Skill and pledge rules need SkillsNeeded and Pledges to be included.
public static class ProjectRules
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // The deadline day itself still counts as open
    public static bool IsDeadlinePassed(this Project project) => project.Deadline < Today;

    public static int DaysLeft(this Project project) => project.Deadline.DayNumber - Today.DayNumber;

    // Only open projects before their deadline accept pledges
    public static bool AcceptsPledges(this Project project) =>
        project.Status == ProjectStatus.Open && !project.IsDeadlinePassed();

    // Only pledges the owner accepted count for progress and hours
    public static IEnumerable<Pledge> AcceptedPledges(this Project project) =>
        project.Pledges.Where(p => p.Status == PledgeStatus.Accepted);

    public static int PendingCount(this Project project) =>
        project.Pledges.Count(p => p.Status == PledgeStatus.Pending);

    public static bool IsSkillCovered(this Project project, int skillId) =>
        project.AcceptedPledges().Any(p => p.SkillId == skillId);

    public static int CoveredSkillCount(this Project project) =>
        project.SkillsNeeded.Count(s => project.IsSkillCovered(s.Id));

    public static int TotalHours(this Project project) => project.AcceptedPledges().Sum(p => p.Hours);

    public static bool HasGoal(this Project project) => project.HoursGoal is > 0;

    // Accepted hours as a percentage of the hours goal (max 100), 0 without a goal
    public static int GoalPercent(this Project project) =>
        project.HoursGoal is > 0 ? Math.Min(100, project.TotalHours() * 100 / project.HoursGoal.Value) : 0;

    // A student cannot offer the same skill twice (a declined pledge may be offered again)
    public static bool HasActivePledge(this Project project, string? userId, int skillId) =>
        project.Pledges.Any(p => p.UserId == userId && p.SkillId == skillId && p.Status != PledgeStatus.Declined);
}
