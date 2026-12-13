using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// Student profiles: university, study field, country and bio
public class ProfilesController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /Profiles/Details/{userId} – everyone can see a profile
    public async Task<IActionResult> Details(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var model = new ProfilePageViewModel
        {
            UserId = user.Id,
            UserName = user.UserName ?? "unknown",
            IsMe = user.Id == userManager.GetUserId(User),
            Profile = await context.StudentProfiles.AsNoTracking().Include(p => p.Skills).FirstOrDefaultAsync(p => p.UserId == id),
            Projects = await context.Projects
                .AsNoTracking()
                .Include(p => p.Owner)
                .Include(p => p.SkillsNeeded)
                .Include(p => p.SkillGoals)
                .Include(p => p.Pledges)
                .Where(p => p.OwnerId == id)
                .OrderByDescending(p => p.CreatedAt)
                .AsSplitQuery()
                .ToListAsync(),
            AcceptedPledges = await context.Pledges
                .AsNoTracking()
                .Include(p => p.Project)
                .Include(p => p.Skill)
                .Where(p => p.UserId == id && p.Status == PledgeStatus.Accepted)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync()
        };

        return View(model);
    }

    // GET: /Profiles/Me – my own profile page
    [Authorize]
    public IActionResult Me() => RedirectToAction(nameof(Details), new { id = userManager.GetUserId(User) });

    // GET: /Profiles/Edit – edit my own profile (created on first save)
    [Authorize]
    public async Task<IActionResult> Edit()
    {
        var userId = userManager.GetUserId(User);
        var profile = await context.StudentProfiles.AsNoTracking().Include(p => p.Skills).FirstOrDefaultAsync(p => p.UserId == userId);

        var model = new ProfileFormViewModel
        {
            DisplayName = profile?.DisplayName ?? string.Empty,
            University = profile?.University,
            StudyField = profile?.StudyField,
            Country = profile?.Country,
            Bio = profile?.Bio,
            SelectedSkillIds = profile?.Skills.Select(s => s.Id).ToList() ?? []
        };
        await LoadSkillsAsync(model);

        return View(model);
    }

    // POST: /Profiles/Edit
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSkillsAsync(model);
            return View(model);
        }

        var userId = userManager.GetUserId(User)!;
        var profile = await context.StudentProfiles.Include(p => p.Skills).FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile is null)
        {
            profile = new StudentProfile { UserId = userId };
            context.StudentProfiles.Add(profile);
        }

        profile.DisplayName = model.DisplayName.Trim();
        profile.University = Clean(model.University);
        profile.StudyField = Clean(model.StudyField);
        profile.Country = Clean(model.Country);
        profile.Bio = Clean(model.Bio);

        // Replace the skills with the selection (only skills that exist)
        var ids = model.SelectedSkillIds.Distinct().ToList();
        var skills = await context.Skills.Where(s => ids.Contains(s.Id)).ToListAsync();
        profile.Skills.Clear();
        profile.Skills.AddRange(skills);

        await context.SaveChangesAsync();

        TempData["Success"] = "Your profile was saved.";
        return RedirectToAction(nameof(Details), new { id = userId });
    }

    private async Task LoadSkillsAsync(ProfileFormViewModel model)
    {
        model.AvailableSkills = await context.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
