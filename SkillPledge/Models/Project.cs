using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models;

// A project posted by a student that needs skills and time
public class Project
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly Deadline { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Open;

    public ProjectCategory Category { get; set; } = ProjectCategory.Other;

    // Optional goal: how many hours of help the project needs in total (the "funding goal")
    [Range(1, 2000)]
    [Display(Name = "Hours needed")]
    public int? HoursGoal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string OwnerId { get; set; } = string.Empty;
    public IdentityUser? Owner { get; set; }

    public List<Skill> SkillsNeeded { get; set; } = [];
    public List<Pledge> Pledges { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
    public List<ProjectUpdate> Updates { get; set; } = [];
}
