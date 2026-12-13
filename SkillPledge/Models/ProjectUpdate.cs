using System.ComponentModel.DataAnnotations;

namespace SkillPledge.Models;

// News the project owner posts for everyone who follows the project ("updates" like on Kickstarter)
public class ProjectUpdate
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
