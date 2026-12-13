using System.ComponentModel.DataAnnotations;

namespace SkillPledge.Models;

// Optional: how many hours of one skill a project needs (e.g. 20 h of UX design).
// A needed skill without a row here has no hours goal.
public class ProjectSkillGoal
{
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public int SkillId { get; set; }
    public Skill? Skill { get; set; }

    [Range(1, 500)]
    public int Hours { get; set; }
}
