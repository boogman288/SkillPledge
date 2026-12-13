using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// "My SkillPledge": my projects and the knowledge I offered
public class DashboardViewModel
{
    public List<Project> MyProjects { get; set; } = [];
    public List<Pledge> MyPledges { get; set; } = [];

    // Owners asked me to help (open requests first)
    public List<HelpRequest> RequestsForMe { get; set; } = [];

    // Requests I sent to other students for my projects
    public List<HelpRequest> RequestsSent { get; set; } = [];

    public int OpenRequestsForMe => RequestsForMe.Count(r => r.Status == HelpRequestStatus.Pending);

    // Projects I saved for later (newest first)
    public List<Project> Saved { get; set; } = [];

    // Open projects of others that need skills I have offered before or listed on my profile
    public List<Project> Recommended { get; set; } = [];

    // The skill ids I have offered somewhere (to highlight matches)
    public HashSet<int> MySkillIds { get; set; } = [];

    public string UserId { get; set; } = string.Empty;

    // Show a "complete your profile" hint when false
    public bool HasProfile { get; set; }

    // Pledges on my projects that wait for my answer
    public int PendingOnMyProjects => MyProjects.Sum(p => p.PendingCount());

    // Hours other students offered to my projects (accepted pledges)
    public int HoursReceived => MyProjects.Sum(p => p.TotalHours());

    // Projects I support with an accepted pledge, and how many are finished
    public TrackRecord Track => TrackRecord.FromPledges(MyPledges);

    // Hours I offered to other projects (not counting declined pledges)
    public int HoursOffered => MyPledges.Where(p => p.Status != PledgeStatus.Declined).Sum(p => p.Hours);
}
