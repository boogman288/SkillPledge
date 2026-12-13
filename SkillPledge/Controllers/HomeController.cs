using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        // GET: / – live numbers and the newest open projects
        public async Task<IActionResult> Index()
        {
            var today = ProjectRules.Today;

            var model = new HomeViewModel
            {
                ProjectCount = await context.Projects.CountAsync(),
                OpenProjectCount = await context.Projects
                    .CountAsync(p => p.Status == ProjectStatus.Open && p.Deadline >= today),
                PledgeCount = await context.Pledges.CountAsync(p => p.Status == PledgeStatus.Accepted),
                TotalHours = await context.Pledges
                    .Where(p => p.Status == PledgeStatus.Accepted)
                    .SumAsync(p => p.Hours),
                NewestOpenProjects = await context.Projects
                    .AsNoTracking()
                    .Include(p => p.Owner)
                    .Include(p => p.SkillsNeeded)
                    .Include(p => p.SkillGoals)
                    .Include(p => p.Pledges)
                    .Where(p => p.Status == ProjectStatus.Open && p.Deadline >= today)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .AsSplitQuery()
                    .ToListAsync()
            };

            var supported = await context.Projects
                .Where(p => p.Pledges.Any(pl => pl.Status == PledgeStatus.Accepted))
                .Select(p => p.Status)
                .ToListAsync();
            model.Track = new TrackRecord(supported.Count, supported.Count(s => s == ProjectStatus.Completed));

            model.MostWantedSkills = await GetMostWantedSkillsAsync(today);
            model.TopHelpers = await GetTopHelpersAsync();

            // Open projects per category, every category shown (also with 0)
            var perCategory = await context.Projects
                .Where(p => p.Status == ProjectStatus.Open && p.Deadline >= today)
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToListAsync();
            model.Categories = Enum.GetValues<ProjectCategory>()
                .Where(c => c != ProjectCategory.Other)
                .Select(c => new CategoryCount(c, perCategory.FirstOrDefault(x => x.Category == c)?.Count ?? 0))
                .ToList();

            // Students per country
            var countries = await context.StudentProfiles
                .Where(p => p.Country != null && p.Country != "")
                .GroupBy(p => p.Country!)
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .ToListAsync();
            model.Countries = countries
                .OrderByDescending(c => c.Count)
                .ThenBy(c => c.Country)
                .Select(c => new CountryCount(c.Country, c.Count))
                .ToList();
            model.StudentCount = await context.StudentProfiles.CountAsync();

            // Community voices: the newest comments with their project
            model.LatestComments = await context.Comments
                .AsNoTracking()
                .Include(c => c.Project)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .Take(3)
                .ToListAsync();

            return View(model);
        }

        // Top 5 skills that open projects still need (a skill with a pledge counts as covered)
        private async Task<List<SkillDemand>> GetMostWantedSkillsAsync(DateOnly today)
        {
            var openProjects = await context.Projects
                .AsNoTracking()
                .Include(p => p.SkillsNeeded)
                .Include(p => p.SkillGoals)
                .Include(p => p.Pledges)
                .Where(p => p.Status == ProjectStatus.Open && p.Deadline >= today)
                .AsSplitQuery()
                .ToListAsync();

            return openProjects
                .SelectMany(p => p.SkillsNeeded.Where(s => !p.IsSkillCovered(s.Id)))
                .GroupBy(s => new { s.Id, s.Name })
                .Select(g => new SkillDemand(g.Key.Id, g.Key.Name, g.Count()))
                .OrderByDescending(d => d.ProjectCount)
                .ThenBy(d => d.Name)
                .Take(5)
                .ToList();
        }

        // Top 5 students by accepted hours
        private async Task<List<HelperStat>> GetTopHelpersAsync()
        {
            var rows = await context.Pledges
                .Where(p => p.Status == PledgeStatus.Accepted)
                .GroupBy(p => new { p.UserId, p.User!.UserName })
                .Select(g => new { g.Key.UserId, g.Key.UserName, Hours = g.Sum(p => p.Hours), Count = g.Count() })
                .OrderByDescending(r => r.Hours)
                .Take(5)
                .ToListAsync();

            return rows.Select(r => new HelperStat(r.UserId, r.UserName ?? "unknown", r.Hours, r.Count)).ToList();
        }

        // GET: /Home/Help – customer support: FAQ and contact
        public IActionResult Help()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Friendly page for status codes without content, e.g. 404 (see UseStatusCodePagesWithReExecute)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HttpStatus(int code)
        {
            Response.StatusCode = code;
            return code == StatusCodes.Status404NotFound ? View("NotFound") : View("StatusError", code);
        }
    }
}
