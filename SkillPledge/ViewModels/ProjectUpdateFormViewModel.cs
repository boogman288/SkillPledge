using System.ComponentModel.DataAnnotations;

namespace SkillPledge.ViewModels;

// Data of the "Post an update" form on the project page (owner only)
public class ProjectUpdateFormViewModel
{
    [Required(ErrorMessage = "Give your update a title.")]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Write what is new.")]
    [MaxLength(2000)]
    public string Text { get; set; } = string.Empty;
}
