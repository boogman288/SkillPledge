using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models;

// Public profile of a student (one per user)
public class StudentProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    [Required, MaxLength(60)]
    [Display(Name = "Name")]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? University { get; set; }

    [MaxLength(100)]
    [Display(Name = "Study field")]
    public string? StudyField { get; set; }

    [MaxLength(60)]
    public string? Country { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    // Skills the student can offer (many-to-many through the table ProfileSkills)
    public List<Skill> Skills { get; set; } = [];
}
