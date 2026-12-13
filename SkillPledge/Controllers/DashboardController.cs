using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// "My SkillPledge": my projects with their progress and the knowledge I offered
[Authorize]
public class DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /Dashboard
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);

        var model = new DashboardViewModel
        {
            MyProjects = await context.Projects
                .AsNoTracking()
                .Include(p => p.SkillsNeeded)
                .Include(p => p.Pledges)
                .Where(p => p.OwnerId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .AsSplitQuery()
                .ToListAsync(),
            MyPledges = await context.Pledges
                .AsNoTracking()
                .Include(p => p.Project)
                .Include(p => p.Skill)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync()
        };

        // My skills = skills I offered in pledges + skills on my profile
        var profile = await context.StudentProfiles
            .AsNoTracking()
            .Include(p => p.Skills)
            .FirstOrDefaultAsync(p => p.UserId == userId);
        model.MySkillIds = model.MyPledges.Select(p => p.SkillId)
            .Concat(profile?.Skills.Select(s => s.Id) ?? [])
            .ToHashSet();
        model.HasProfile = profile is not null;

        // Saved projects, newest saved first
        var savedIds = await context.SavedProjects
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => s.ProjectId)
            .ToListAsync();
        var savedProjects = await context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.Pledges)
            .Where(p => savedIds.Contains(p.Id))
            .AsSplitQuery()
            .ToListAsync();
        model.Saved = savedProjects.OrderBy(p => savedIds.IndexOf(p.Id)).ToList();
        model.UserId = userId ?? string.Empty;
        model.Recommended = await GetRecommendationsAsync(userId, model.MySkillIds);

        return View(model);
    }

    // Open projects of other students that need one of my skills which I have not offered to them yet.
    // Most matching skills first, then the soonest deadline.
    private async Task<List<Project>> GetRecommendationsAsync(string? userId, HashSet<int> mySkillIds)
    {
        if (mySkillIds.Count == 0)
        {
            return [];
        }

        var today = ProjectRules.Today;
        var ids = mySkillIds.ToList();

        var candidates = await context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.Pledges)
            .Where(p => p.OwnerId != userId
                        && p.Status == ProjectStatus.Open
                        && p.Deadline >= today
                        && p.SkillsNeeded.Any(s => ids.Contains(s.Id)))
            .AsSplitQuery()
            .ToListAsync();

        return candidates
            .Select(p => new
            {
                Project = p,
                Matches = p.SkillsNeeded.Count(s => mySkillIds.Contains(s.Id) && !p.HasActivePledge(userId, s.Id))
            })
            .Where(x => x.Matches > 0)
            .OrderByDescending(x => x.Matches)
            .ThenBy(x => x.Project.Deadline)
            .Take(3)
            .Select(x => x.Project)
            .ToList();
    }
}
