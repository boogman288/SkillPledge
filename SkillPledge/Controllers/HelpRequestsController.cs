using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// Project owners ask students to help with a skill; the student pledges (accepts) or declines
[Authorize]
public class HelpRequestsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /HelpRequests/Create?toUserId=...&projectId=5&skillId=3
    public async Task<IActionResult> Create(string? toUserId, int? projectId, int? skillId)
    {
        var target = await FindStudentAsync(toUserId);
        if (target is null)
        {
            return NotFound();
        }

        if (target.Id == userManager.GetUserId(User))
        {
            TempData["Warning"] = "You cannot ask yourself for help.";
            return RedirectToAction("Index", "Students");
        }

        var model = new HelpRequestFormViewModel { ToUserId = target.Id, ProjectId = projectId, SkillId = skillId };
        await FillAsync(model, target);

        // Preselect the only project, and a skill the student offers
        model.ProjectId ??= model.MyProjects.Count == 1 ? model.MyProjects[0].Id : null;
        var project = model.MyProjects.FirstOrDefault(p => p.Id == model.ProjectId);
        if (project is null)
        {
            model.ProjectId = null;
            model.SkillId = null;
        }
        else if (model.SkillId is null || project.SkillsNeeded.All(s => s.Id != model.SkillId)
                 || model.Blocked.Contains(HelpRequestFormViewModel.Key(project.Id, model.SkillId.Value)))
        {
            model.SkillId = project.SkillsNeeded
                .Where(s => !model.Blocked.Contains(HelpRequestFormViewModel.Key(project.Id, s.Id)))
                .OrderByDescending(s => model.Offers(s.Id))
                .Select(s => (int?)s.Id)
                .FirstOrDefault();
        }

        return View(model);
    }

    // POST: /HelpRequests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HelpRequestFormViewModel model)
    {
        var target = await FindStudentAsync(model.ToUserId);
        if (target is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User)!;
        if (target.Id == userId)
        {
            return Forbid();
        }

        await FillAsync(model, target);

        // Only my own open projects, only a skill that project needs, never the same request twice
        var project = model.MyProjects.FirstOrDefault(p => p.Id == model.ProjectId);
        if (model.ProjectId is not null && project is null)
        {
            ModelState.AddModelError(nameof(model.ProjectId), "Choose one of your open projects.");
        }
        else if (project is not null && model.SkillId is not null)
        {
            if (project.SkillsNeeded.All(s => s.Id != model.SkillId))
            {
                ModelState.AddModelError(nameof(model.SkillId), "Choose a skill this project needs.");
            }
            else if (model.Blocked.Contains(HelpRequestFormViewModel.Key(project.Id, model.SkillId.Value)))
            {
                ModelState.AddModelError(nameof(model.SkillId), $"{model.ToName} was already asked for this skill or already offered it.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.HelpRequests.Add(new HelpRequest
        {
            ProjectId = project!.Id,
            FromUserId = userId,
            ToUserId = target.Id,
            SkillId = model.SkillId!.Value,
            Message = string.IsNullOrWhiteSpace(model.Message) ? null : model.Message.Trim(),
            Status = HelpRequestStatus.Pending
        });
        await context.SaveChangesAsync();

        TempData["Success"] = $"Request sent! {model.ToName} sees it on their My SkillPledge page.";
        return RedirectToAction("Index", "Dashboard", null, "sent");
    }

    // POST: /HelpRequests/Decline/5 – only the student who was asked
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decline(int id)
    {
        var request = await context.HelpRequests.FirstOrDefaultAsync(r => r.Id == id);
        if (request is null)
        {
            return NotFound();
        }

        if (request.ToUserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (request.Status == HelpRequestStatus.Pending)
        {
            request.Status = HelpRequestStatus.Declined;
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Request declined. The owner can ask someone else.";
        return RedirectToAction("Index", "Dashboard", null, "requests");
    }

    // POST: /HelpRequests/Cancel/5 – only the owner who asked, only while it is open
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var request = await context.HelpRequests.FirstOrDefaultAsync(r => r.Id == id);
        if (request is null)
        {
            return NotFound();
        }

        if (request.FromUserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (request.Status == HelpRequestStatus.Pending)
        {
            context.HelpRequests.Remove(request);
            await context.SaveChangesAsync();
            TempData["Success"] = "Your request was cancelled.";
        }

        return RedirectToAction("Index", "Dashboard", null, "sent");
    }

    private async Task<IdentityUser?> FindStudentAsync(string? userId) =>
        string.IsNullOrEmpty(userId) ? null : await userManager.FindByIdAsync(userId);

    // The student's profile, my open projects and what may not be asked again
    private async Task FillAsync(HelpRequestFormViewModel model, IdentityUser target)
    {
        var userId = userManager.GetUserId(User);
        var today = ProjectRules.Today;

        model.ToProfile = await context.StudentProfiles
            .AsNoTracking()
            .Include(p => p.Skills)
            .FirstOrDefaultAsync(p => p.UserId == target.Id);
        model.ToName = model.ToProfile?.DisplayName ?? target.UserName ?? "This student";

        model.MyProjects = await context.Projects
            .AsNoTracking()
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .Include(p => p.Pledges)
            .Where(p => p.OwnerId == userId && p.Status == ProjectStatus.Open && p.Deadline >= today)
            .OrderByDescending(p => p.CreatedAt)
            .AsSplitQuery()
            .ToListAsync();

        var projectIds = model.MyProjects.Select(p => p.Id).ToList();
        var asked = await context.HelpRequests
            .Where(r => r.ToUserId == target.Id && projectIds.Contains(r.ProjectId) && r.Status != HelpRequestStatus.Declined)
            .Select(r => new { r.ProjectId, r.SkillId })
            .ToListAsync();

        model.Blocked = asked.Select(a => HelpRequestFormViewModel.Key(a.ProjectId, a.SkillId))
            .Concat(model.MyProjects.SelectMany(p => p.Pledges
                .Where(pl => pl.UserId == target.Id && pl.Status != PledgeStatus.Declined)
                .Select(pl => HelpRequestFormViewModel.Key(p.Id, pl.SkillId))))
            .ToHashSet();
    }
}
