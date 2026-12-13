using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models;

// A project a student saved to look at later ("bookmark")
public class SavedProject
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
