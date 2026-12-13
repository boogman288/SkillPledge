using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// Data of the Create and Edit project forms (never bind the Project entity directly)
public class ProjectFormViewModel : IValidatableObject
{
    // 0 = new project; only used to choose the form title and action
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly Deadline { get; set; }

    // Only shown on the Edit form
    public ProjectStatus Status { get; set; } = ProjectStatus.Open;

    public ProjectCategory Category { get; set; } = ProjectCategory.Other;

    // Optional hours needed per selected skill: SkillHours[skillId] = hours (empty = no goal)
    public Dictionary<int, int?> SkillHours { get; set; } = [];

    // Optional picture (JPG, PNG or WebP, max 2 MB)
    [Display(Name = "Picture")]
    public IFormFile? Image { get; set; }

    // Edit form: remove the current picture
    [Display(Name = "Remove the current picture")]
    public bool RemoveImage { get; set; }

    // Edit form: URL of the current picture, filled by the controller
    [ValidateNever]
    public string? CurrentImageUrl { get; set; }

    [Display(Name = "Skills needed")]
    public List<int> SelectedSkillIds { get; set; } = [];

    // Checkbox list for the form, filled by the controller
    [ValidateNever]
    public List<Skill> AvailableSkills { get; set; } = [];

    public bool IsNew => Id == 0;

    // Hours typed for a skill, or null
    public int? HoursFor(int skillId) => SkillHours.TryGetValue(skillId, out var hours) ? hours : null;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SelectedSkillIds.Count == 0)
        {
            yield return new ValidationResult("Choose at least one skill.", new[] { nameof(SelectedSkillIds) });
        }

        if (SelectedSkillIds.Any(id => SkillHours.TryGetValue(id, out var hours) && hours is < 1 or > 500))
        {
            yield return new ValidationResult("Hours per skill must be between 1 and 500, or empty.", new[] { nameof(SkillHours) });
        }
    }
}
