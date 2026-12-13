using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// Community directory: every student with a profile, their skills and how much they helped
public class StudentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /Students?search=...&skillId=...&country=...&forProject=5
    // forProject: the owner looks for help for one of their projects (from the project page)
    public async Task<IActionResult> Index(string? search, int? skillId, string? country, int? forProject)
    {
        IQueryable<StudentProfile> query = context.StudentProfiles
            .AsNoTracking()
            .Include(p => p.Skills);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.DisplayName.Contains(term)
                                     || (p.StudyField != null && p.StudyField.Contains(term))
                                     || (p.University != null && p.University.Contains(term)));
        }

        if (skillId is not null)
        {
            query = query.Where(p => p.Skills.Any(s => s.Id == skillId));
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            query = query.Where(p => p.Country == country);
        }

        var profiles = await query.ToListAsync();
        var userIds = profiles.Select(p => p.UserId).ToList();

        // Accepted hours and pledges per student, and projects per owner (one query each)
        var pledgeStats = await context.Pledges
            .Where(p => userIds.Contains(p.UserId) && p.Status == PledgeStatus.Accepted)
            .GroupBy(p => p.UserId)
            .Select(g => new { UserId = g.Key, Hours = g.Sum(p => p.Hours), Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId);

        var projectCounts = await context.Projects
            .Where(p => userIds.Contains(p.OwnerId))
            .GroupBy(p => p.OwnerId)
            .Select(g => new { OwnerId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.OwnerId, x => x.Count);

        var students = profiles
            .Select(p => new StudentCard(
                p,
                pledgeStats.TryGetValue(p.UserId, out var stat) ? stat.Hours : 0,
                stat?.Count ?? 0,
                projectCounts.GetValueOrDefault(p.UserId)))
            .OrderByDescending(s => s.HoursGiven)
            .ThenBy(s => s.Profile.DisplayName)
            .ToList();

        var userId = userManager.GetUserId(User);
        var model = new StudentsViewModel
        {
            UserId = userId,
            ForProject = forProject is null || userId is null
                ? null
                : await context.Projects.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == forProject && p.OwnerId == userId),
            Students = students,
            Search = search,
            SkillId = skillId,
            Country = country,
            Skills = await context.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync(),
            Countries = await context.StudentProfiles
                .Where(p => p.Country != null && p.Country != "")
                .Select(p => p.Country!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync()
        };

        return View(model);
    }
}
