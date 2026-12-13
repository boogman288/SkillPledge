using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// "Students" page: find helpers by skill, country or name
public class StudentsViewModel
{
    public List<StudentCard> Students { get; set; } = [];
    public string? Search { get; set; }
    public int? SkillId { get; set; }
    public string? Country { get; set; }
    public List<Skill> Skills { get; set; } = [];
    public List<string> Countries { get; set; } = [];

    // Logged-in student (no "Ask for help" on your own card)
    public string? UserId { get; set; }

    // Set when an owner looks for help for this project of theirs
    public Project? ForProject { get; set; }
}

// One student on the Students page with their numbers
public record StudentCard(StudentProfile Profile, int HoursGiven, int Pledges, int Projects);
