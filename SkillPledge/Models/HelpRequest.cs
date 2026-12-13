using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models;

// A project owner asks a student to help with one skill.
// The student accepts by pledging that skill, or declines.
public class HelpRequest
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    // The project owner who asks
    [Required]
    public string FromUserId { get; set; } = string.Empty;
    public IdentityUser? FromUser { get; set; }

    // The student who is asked
    [Required]
    public string ToUserId { get; set; } = string.Empty;
    public IdentityUser? ToUser { get; set; }

    public int SkillId { get; set; }
    public Skill? Skill { get; set; }

    [MaxLength(500)]
    public string? Message { get; set; }

    public HelpRequestStatus Status { get; set; } = HelpRequestStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
