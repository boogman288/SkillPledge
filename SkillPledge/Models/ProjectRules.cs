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

    // ---------- Hours goals per skill (need SkillGoals and Pledges included) ----------

    // Hours goal of one skill, or null when the owner set no hours for it
    public static int? HoursGoalFor(this Project project, int skillId) =>
        project.SkillGoals.FirstOrDefault(g => g.SkillId == skillId)?.Hours;

    // Accepted hours for one skill
    public static int HoursFor(this Project project, int skillId) =>
        project.AcceptedPledges().Where(p => p.SkillId == skillId).Sum(p => p.Hours);

    // Hours still needed for one skill (0 when reached), null without a goal
    public static int? HoursStillNeeded(this Project project, int skillId) =>
        project.HoursGoalFor(skillId) is int goal ? Math.Max(0, goal - project.HoursFor(skillId)) : null;

    // Percentage of one skill's goal (max 100), 0 without a goal
    public static int SkillGoalPercent(this Project project, int skillId) =>
        project.HoursGoalFor(skillId) is int goal and > 0 ? Math.Min(100, project.HoursFor(skillId) * 100 / goal) : 0;

    // Goals only count for skills the project still needs
    private static IEnumerable<ProjectSkillGoal> ActiveGoals(this Project project) =>
        project.SkillGoals.Where(g => g.Hours > 0 && project.SkillsNeeded.Any(s => s.Id == g.SkillId));

    public static bool HasGoal(this Project project) => project.ActiveGoals().Any();

    // Sum of the hours goals of all skills
    public static int GoalHours(this Project project) => project.ActiveGoals().Sum(g => g.Hours);

    // Accepted hours that count for the goals (extra hours on a full skill do not count twice)
    public static int GoalHoursDone(this Project project) =>
        project.ActiveGoals().Sum(g => Math.Min(g.Hours, project.HoursFor(g.SkillId)));

    // Progress towards all hours goals as a percentage (max 100), 0 without goals
    public static int GoalPercent(this Project project) =>
        project.GoalHours() is > 0 and var total ? Math.Min(100, project.GoalHoursDone() * 100 / total) : 0;

    // A student cannot offer the same skill twice (a declined pledge may be offered again)
    public static bool HasActivePledge(this Project project, string? userId, int skillId) =>
        project.Pledges.Any(p => p.UserId == userId && p.SkillId == skillId && p.Status != PledgeStatus.Declined);
}
