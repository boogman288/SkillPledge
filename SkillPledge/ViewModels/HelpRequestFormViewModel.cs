using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// "Ask for help" form: a project owner invites a student to help with one skill
public class HelpRequestFormViewModel
{
    [Required]
    public string ToUserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose one of your projects.")]
    [Display(Name = "Project")]
    public int? ProjectId { get; set; }

    [Required(ErrorMessage = "Choose the skill you need.")]
    [Display(Name = "Skill")]
    public int? SkillId { get; set; }

    [MaxLength(500)]
    public string? Message { get; set; }

    // Filled by the controller, not by the form
    [ValidateNever]
    public StudentProfile? ToProfile { get; set; }

    [ValidateNever]
    public string ToName { get; set; } = string.Empty;

    // My open projects that can still get help
    [ValidateNever]
    public List<Project> MyProjects { get; set; } = [];

    // "projectId-skillId" combinations that cannot be asked again (already asked or pledged)
    [ValidateNever]
    public HashSet<string> Blocked { get; set; } = [];

    public static string Key(int projectId, int skillId) => $"{projectId}-{skillId}";

    public bool Offers(int skillId) => ToProfile?.Skills.Any(s => s.Id == skillId) == true;
}
