using System.ComponentModel.DataAnnotations;

namespace SkillPledge.ViewModels;

// Data of the "Edit my profile" form
public class ProfileFormViewModel
{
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

    // Skills I can offer (chips on the form)
    public List<int> SelectedSkillIds { get; set; } = [];

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public List<SkillPledge.Models.Skill> AvailableSkills { get; set; } = [];
}
