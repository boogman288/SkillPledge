using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.Services;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

public class ProjectsController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager,
    ProjectImageStore images) : Controller
{
    // GET: /Projects?search=...&skillId=...&sort=... – cards with search, skill filter and sort
    public async Task<IActionResult> Index(string? search, int? skillId, ProjectCategory? category, string? sort)
    {
        IQueryable<Project> query = context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .Include(p => p.Pledges);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Description.Contains(term));
        }

        if (skillId is not null)
        {
            query = query.Where(p => p.SkillsNeeded.Any(s => s.Id == skillId));
        }

        if (category is not null)
        {
            query = query.Where(p => p.Category == category);
        }

        // newest (default), deadline = soonest first, pledges = most pledges first
        query = sort switch
        {
            "deadline" => query.OrderBy(p => p.Deadline).ThenByDescending(p => p.CreatedAt),
            "pledges" => query.OrderByDescending(p => p.Pledges.Count(pl => pl.Status == PledgeStatus.Accepted)).ThenByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var model = new ProjectIndexViewModel
        {
            Projects = await query.AsSplitQuery().ToListAsync(),
            Search = search,
            SkillId = skillId,
            Category = category,
            Sort = sort is "deadline" or "pledges" ? sort : "newest",
            Skills = await context.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync()
        };

        return View(model);
    }

    // GET: /Projects/Details/5 – description and pledges; unknown id returns 404
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .Include(p => p.Pledges).ThenInclude(pl => pl.User)
            .Include(p => p.Pledges).ThenInclude(pl => pl.Skill)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .Include(p => p.Updates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }

    // GET: /Projects/Create
    [Authorize]
    public async Task<IActionResult> Create()
    {
        var model = new ProjectFormViewModel
        {
            Deadline = ProjectRules.Today.AddDays(30)
        };
        await LoadSkillsAsync(model);
        return View(model);
    }

    // POST: /Projects/Create
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel model)
    {
        model.Id = 0;

        if (model.Deadline <= ProjectRules.Today)
        {
            ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future.");
        }

        var skills = await GetSelectedSkillsAsync(model);
        ValidateImage(model);

        if (!ModelState.IsValid)
        {
            await LoadSkillsAsync(model);
            return View(model);
        }

        var project = new Project
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Deadline = model.Deadline,
            Status = ProjectStatus.Open,
            Category = model.Category,
            OwnerId = userManager.GetUserId(User)!,
            SkillsNeeded = skills,
            SkillGoals = skills
                .Where(skill => model.HoursFor(skill.Id) is > 0)
                .Select(skill => new ProjectSkillGoal { SkillId = skill.Id, Hours = model.HoursFor(skill.Id)!.Value })
                .ToList()
        };

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        if (model.Image is not null)
        {
            await images.SaveAsync(project.Id, model.Image);
        }

        TempData["Success"] = $"Project \"{project.Title}\" was posted.";
        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    // GET: /Projects/Edit/5 – only the owner
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await context.Projects
            .AsNoTracking()
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        var model = new ProjectFormViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            Deadline = project.Deadline,
            Status = project.Status,
            Category = project.Category,
            SelectedSkillIds = project.SkillsNeeded.Select(s => s.Id).ToList(),
            SkillHours = project.SkillGoals.ToDictionary(g => g.SkillId, g => (int?)g.Hours),
            CurrentImageUrl = images.GetUrl(project.Id)
        };
        await LoadSkillsAsync(model);
        return View(model);
    }

    // POST: /Projects/Edit/5 – only the owner, can also change the status
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel model)
    {
        var project = await context.Projects
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        model.Id = id;

        // The deadline cannot be moved into the past (an unchanged old deadline is allowed)
        if (model.Deadline != project.Deadline && model.Deadline < ProjectRules.Today)
        {
            ModelState.AddModelError(nameof(model.Deadline), "The deadline cannot be moved into the past.");
        }

        var skills = await GetSelectedSkillsAsync(model);
        ValidateImage(model);

        if (!ModelState.IsValid)
        {
            model.CurrentImageUrl = images.GetUrl(id);
            await LoadSkillsAsync(model);
            return View(model);
        }

        project.Title = model.Title.Trim();
        project.Description = model.Description.Trim();
        project.Deadline = model.Deadline;
        project.Status = model.Status;
        project.Category = model.Category;

        // Replace the needed skills with the selection
        project.SkillsNeeded.Clear();
        project.SkillsNeeded.AddRange(skills);

        // Hours per skill: update, remove or add goals (no goal for skills that are not needed any more)
        foreach (var goal in project.SkillGoals.ToList())
        {
            var hours = skills.Any(s => s.Id == goal.SkillId) ? model.HoursFor(goal.SkillId) : null;
            if (hours is > 0)
            {
                goal.Hours = hours.Value;
            }
            else
            {
                project.SkillGoals.Remove(goal);
            }
        }
        foreach (var skill in skills.Where(s => project.SkillGoals.All(g => g.SkillId != s.Id) && model.HoursFor(s.Id) is > 0))
        {
            project.SkillGoals.Add(new ProjectSkillGoal { SkillId = skill.Id, Hours = model.HoursFor(skill.Id)!.Value });
        }

        await context.SaveChangesAsync();

        if (model.Image is not null)
        {
            await images.SaveAsync(project.Id, model.Image);
        }
        else if (model.RemoveImage)
        {
            images.Delete(project.Id);
        }

        TempData["Success"] = "Your changes were saved.";
        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    // GET: /Projects/Delete/5 – confirmation page, only the owner
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await context.Projects
            .AsNoTracking()
            .Include(p => p.Pledges)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        return View(project);
    }

    // POST: /Projects/Delete/5 – its pledges are deleted too (cascade)
    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await context.Projects.FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        context.Projects.Remove(project);
        await context.SaveChangesAsync();
        images.Delete(project.Id);

        TempData["Success"] = $"Project \"{project.Title}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Projects/ToggleSave/5 – save a project for later, or remove it again
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSave(int id, string? returnUrl)
    {
        var project = await context.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (project is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User)!;
        var saved = await context.SavedProjects.FirstOrDefaultAsync(s => s.UserId == userId && s.ProjectId == id);

        if (saved is null)
        {
            context.SavedProjects.Add(new SavedProject { UserId = userId, ProjectId = id });
            TempData["Success"] = $"Saved \"{project.Title}\" – find it on My SkillPledge.";
        }
        else
        {
            context.SavedProjects.Remove(saved);
            TempData["Success"] = $"Removed \"{project.Title}\" from your saved projects.";
        }

        await context.SaveChangesAsync();

        return Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Details), new { id });
    }

    // POST: /Projects/PostUpdate/5 – only the owner posts news for the backers
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostUpdate(int id, ProjectUpdateFormViewModel model)
    {
        var project = await context.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project is null)
        {
            return NotFound();
        }

        if (project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["Warning"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage
                                  ?? "Your update could not be posted.";
            return RedirectToAction(nameof(Details), null, new { id }, "updates");
        }

        context.ProjectUpdates.Add(new ProjectUpdate
        {
            ProjectId = id,
            Title = model.Title.Trim(),
            Text = model.Text.Trim()
        });
        await context.SaveChangesAsync();

        TempData["Success"] = "Your update was posted.";
        return RedirectToAction(nameof(Details), null, new { id }, "updates");
    }

    // POST: /Projects/DeleteUpdate/7 – only the owner
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUpdate(int id)
    {
        var update = await context.ProjectUpdates
            .Include(u => u.Project)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (update?.Project is null)
        {
            return NotFound();
        }

        if (update.Project.OwnerId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        context.ProjectUpdates.Remove(update);
        await context.SaveChangesAsync();

        TempData["Success"] = "The update was deleted.";
        return RedirectToAction(nameof(Details), null, new { id = update.ProjectId }, "updates");
    }

    // Loads the selected skills and adds a model error if one does not exist
    private async Task<List<Skill>> GetSelectedSkillsAsync(ProjectFormViewModel model)
    {
        var ids = model.SelectedSkillIds.Distinct().ToList();
        var skills = await context.Skills.Where(s => ids.Contains(s.Id)).ToListAsync();

        if (skills.Count != ids.Count)
        {
            ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose skills from the list.");
        }

        return skills;
    }

    // Adds a model error when the uploaded picture is not allowed
    private void ValidateImage(ProjectFormViewModel model)
    {
        if (model.Image is null)
        {
            return;
        }

        var error = ProjectImageStore.Validate(model.Image);
        if (error is not null)
        {
            ModelState.AddModelError(nameof(model.Image), error);
        }
    }

    private async Task LoadSkillsAsync(ProjectFormViewModel model)
    {
        model.AvailableSkills = await context.Skills.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
    }
}
