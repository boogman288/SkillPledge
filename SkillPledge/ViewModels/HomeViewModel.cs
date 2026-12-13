using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// Live numbers and the newest open projects for the home page
public class HomeViewModel
{
    public int ProjectCount { get; set; }
    public int OpenProjectCount { get; set; }
    public int PledgeCount { get; set; }
    public int TotalHours { get; set; }
    public List<Project> NewestOpenProjects { get; set; } = [];

    // Projects that got at least one accepted pledge, and how many of them are finished
    public TrackRecord Track { get; set; } = new(0, 0);

    // Skills that the most open projects still need (not covered by a pledge yet)
    public List<SkillDemand> MostWantedSkills { get; set; } = [];

    // Students who offered the most accepted hours
    public List<HelperStat> TopHelpers { get; set; } = [];

    // Open projects per category (for the "Explore by category" tiles)
    public List<CategoryCount> Categories { get; set; } = [];

    // Students per country (flags strip)
    public List<CountryCount> Countries { get; set; } = [];
    public int StudentCount { get; set; }

    // The newest questions and comments under projects ("Community voices")
    public List<Comment> LatestComments { get; set; } = [];
}

public record CategoryCount(ProjectCategory Category, int OpenProjects);

public record CountryCount(string Country, int Students);

// One row of "Top helpers"
public record HelperStat(string UserId, string UserName, int Hours, int PledgeCount);

// One row of "Most wanted skills": a skill and how many open projects still need it
public record SkillDemand(int SkillId, string Name, int ProjectCount);
