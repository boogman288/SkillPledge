using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.Services;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// Offer knowledge to a project (pledge) and withdraw it again
[Authorize]
public class PledgesController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager,
    ProjectImageStore images) : Controller
{
    // GET: /Pledges/Create?projectId=5&skillId=3 (skillId optional: preselects that skill)
    public async Task<IActionResult> Create(int? projectId, int? skillId)
    {
        if (projectId is null)
        {
            return NotFound();
        }

        var project = await LoadProjectAsync(projectId.Value);
        if (project is null)
        {
            return NotFound();
        }

        var problem = CheckCanPledge(project);
        if (problem is not null)
        {
            TempData["Warning"] = problem;
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        var model = new PledgeFormViewModel { ProjectId = project.Id };
        await FillProjectAsync(model, project);

        // Preselect: the skill from the link, else a skill the owner asked me for, else the only skill
        model.SkillId = model.AvailableSkills.Any(s => s.Id == skillId) ? skillId
            : model.Requests.Select(r => (int?)r.SkillId).FirstOrDefault(id => model.AvailableSkills.Any(s => s.Id == id))
              ?? (model.AvailableSkills.Count == 1 ? model.AvailableSkills[0].Id : null);

        // Suggest the hours that skill still needs (between 1 and 40)
        if (model.SkillId is int selected && project.HoursStillNeeded(selected) is int stillNeeded and > 0)
        {
            model.Hours = Math.Clamp(stillNeeded, 1, 40);
        }

        // Nothing left to offer: every needed skill is already pledged by this student
        if (model.AvailableSkills.Count == 0)
        {
            TempData["Warning"] = "You have already offered every skill this project needs.";
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        return View(model);
    }

    // POST: /Pledges/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PledgeFormViewModel model)
    {
        var project = await LoadProjectAsync(model.ProjectId);
        if (project is null)
        {
            return NotFound();
        }

        // Checked again on the server: owner, status and deadline
        var problem = CheckCanPledge(project);
        if (problem is not null)
        {
            TempData["Warning"] = problem;
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        var userId = userManager.GetUserId(User)!;

        if (model.SkillId is not null)
        {
            // Only a skill this project needs can be pledged
            if (!project.SkillsNeeded.Any(s => s.Id == model.SkillId))
            {
                ModelState.AddModelError(nameof(model.SkillId), "Choose one of the skills this project needs.");
            }
            // No duplicate pledges: one student offers a skill to a project only once
            else if (project.HasActivePledge(userId, model.SkillId.Value))
            {
                ModelState.AddModelError(nameof(model.SkillId), "You have already offered this skill to this project.");
            }
        }

        if (!ModelState.IsValid)
        {
            await FillProjectAsync(model, project);
            return View(model);
        }

        context.Pledges.Add(new Pledge
        {
            ProjectId = project.Id,
            UserId = userId,
            SkillId = model.SkillId!.Value,
            Hours = model.Hours,
            Message = string.IsNullOrWhiteSpace(model.Message) ? null : model.Message.Trim(),
            Status = PledgeStatus.Pending
        });

        // A pledge answers the owner's help request for this skill
        var answered = await context.HelpRequests
            .Where(r => r.ProjectId == project.Id && r.ToUserId == userId && r.SkillId == model.SkillId
                        && r.Status == HelpRequestStatus.Pending)
            .ToListAsync();
        answered.ForEach(r => r.Status = HelpRequestStatus.Accepted);

        await context.SaveChangesAsync();

        TempData["Success"] = $"Thank you! You offered {model.Hours} hours to \"{project.Title}\". The owner will accept or decline your pledge.";
        return RedirectToAction("Details", "Projects", new { id = project.Id });
    }

    // POST: /Pledges/Withdraw/7 – only your own pledge; returnUrl brings you back (e.g. to My SkillPledge)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id, string? returnUrl)
    {
        var pledge = await context.Pledges.FirstOrDefaultAsync(p => p.Id == id);
        if (pledge is null)
        {
            return NotFound();
        }

        if (pledge.UserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        context.Pledges.Remove(pledge);
        await context.SaveChangesAsync();

        TempData["Success"] = "Your pledge was withdrawn.";

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    // POST: /Pledges/Accept/7 – only the project owner
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Accept(int id, string? returnUrl) =>
        SetStatusAsync(id, PledgeStatus.Accepted, "Pledge accepted – thank them for backing your project!", returnUrl);

    // POST: /Pledges/Decline/7 – only the project owner
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Decline(int id, string? returnUrl) =>
        SetStatusAsync(id, PledgeStatus.Declined, "Pledge declined.", returnUrl);

    private async Task<IActionResult> SetStatusAsync(int id, PledgeStatus status, string message, string? returnUrl)
    {
        var pledge = await context.Pledges
            .Include(p => p.Project)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pledge?.Project is null)
        {
            return NotFound();
        }

        if (pledge.Project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        pledge.Status = status;
        await context.SaveChangesAsync();

        TempData["Success"] = message;

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    private Task<Project?> LoadProjectAsync(int id) =>
        context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .Include(p => p.Pledges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);

    // Returns a warning text when the current user may not pledge, otherwise null
    private string? CheckCanPledge(Project project)
    {
        if (project.OwnerId == userManager.GetUserId(User))
        {
            return "You cannot pledge to your own project.";
        }

        if (project.Status != ProjectStatus.Open)
        {
            return "Only open projects accept pledges.";
        }

        if (project.IsDeadlinePassed())
        {
            return "The deadline of this project has passed, so it does not accept pledges any more.";
        }

        return null;
    }

    // Project, the skills this student has not offered yet and the owner's open requests
    private async Task FillProjectAsync(PledgeFormViewModel model, Project project)
    {
        var userId = userManager.GetUserId(User);
        model.Project = project;
        model.ProjectTitle = project.Title;
        model.ImageUrl = images.GetUrl(project.Id);
        model.AvailableSkills = project.SkillsNeeded
            .Where(s => !project.HasActivePledge(userId, s.Id))
            .OrderBy(s => s.Name)
            .ToList();
        model.Requests = await context.HelpRequests
            .AsNoTracking()
            .Where(r => r.ProjectId == project.Id && r.ToUserId == userId && r.Status == HelpRequestStatus.Pending)
            .ToListAsync();
    }
}
