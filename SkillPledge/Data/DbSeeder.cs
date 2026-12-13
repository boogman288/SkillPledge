using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

// Applies migrations and adds demo data. Called from Program.cs only in Development.
// "Top up" seeding: everything that is missing is added (by e-mail, skill name or project title),
// so an existing database also gets new demo data without being reset. Names and people are fictional.
public static class DbSeeder
{
    // Demo accounts for local testing only (Development database, never production)
    public const string DemoPassword = "Demo123!";
    public const string AnnaEmail = "anna@skillpledge.test";
    public const string BenEmail = "ben@skillpledge.test";

    private static readonly string[] SkillNames =
    [
        "Marketing", "Business plan", "Graphic design", "UX design", "Web development",
        "Mobile development", "Data analysis", "Financial planning", "Legal advice",
        "Social media", "Photography & video", "Copywriting"
    ];

    private sealed record DemoStudent(string Email, string Name, string University, string StudyField, string Country, string Bio);

    private sealed record DemoPledge(string Email, string Skill, int Hours, string Message, PledgeStatus Status, int DaysAgo);

    private sealed record DemoComment(string Email, string Text, int HoursAgo);

    private sealed record DemoProject(
        string Title,
        string OwnerEmail,
        ProjectCategory Category,
        ProjectStatus Status,
        int DeadlineInDays,
        int CreatedDaysAgo,
        string[] Skills,
        string Description,
        DemoPledge[] Pledges,
        DemoComment[] Comments);

    // International students from the BIP partner universities (fictional people)
    private static readonly DemoStudent[] Students =
    [
        new(AnnaEmail, "Anna Peeters", "UCLL – UC Leuven-Limburg", "Business Management", "Belgium",
            "Business student who loves turning ideas into plans. Ask me about marketing and pitching."),
        new(BenEmail, "Ben Wagner", "Stuttgart Media University", "Media Informatics", "Germany",
            "I build web and mobile apps and like data. Happy to help with dashboards and analysis."),
        new("luka@skillpledge.test", "Luka Horvat", "EFOS – Faculty of Economics and Business in Osijek", "Marketing", "Croatia",
            "Marketing student from Osijek. I organise events and know how to get people talking."),
        new("zuzana@skillpledge.test", "Zuzana Nováková", "University of Ss. Cyril and Methodius in Trnava", "Mass Media Communication", "Slovakia",
            "Photographer and storyteller. I write copy and make short videos."),
        new("kacper@skillpledge.test", "Kacper Wiśniewski", "Bialystok University of Technology", "Computer Science", "Poland",
            "Full-stack developer in the making. I build games in my free time."),
        new("ioana@skillpledge.test", "Ioana Popescu", "Bucharest University of Economic Studies", "Finance", "Romania",
            "Finance student: budgets, business plans and numbers that make sense."),
        new("marta@skillpledge.test", "Marta Zielińska", "University of the National Education Commission, Krakow", "Graphic Design Education", "Poland",
            "Designer and illustrator. Posters, logos and friendly user interfaces.")
    ];

    private static readonly DemoProject[] Projects =
    [
        // The four original demo projects
        new("Campus food-waste app", AnnaEmail, ProjectCategory.Tech, ProjectStatus.Open, 45, 1,
            ["UX design", "Mobile development", "Marketing"],
            "Computer science students build an app that lets campus cafeterias offer leftover meals at a discount " +
            "at the end of the day. We need help with the user experience and a plan to get cafeterias on board.",
            [new(BenEmail, "Marketing", 10, "I can write the pitch for the cafeteria managers.", PledgeStatus.Accepted, 0)],
            [new("luka@skillpledge.test", "Love this! Which campus do you start with?", 20),
             new(AnnaEmail, "Leuven first, then we hope to try it in Osijek too.", 18)]),

        new("Student budget coaching sessions", BenEmail, ProjectCategory.Education, ProjectStatus.Open, 30, 3,
            ["Financial planning", "Graphic design", "Social media"],
            "Finance students want to run free monthly workshops that teach first-year students how to plan their " +
            "budget, save and avoid debt. We need someone to design the material and promote the sessions.",
            [new(AnnaEmail, "Graphic design", 6, "Happy to design the slides and a poster.", PledgeStatus.Accepted, 2)],
            []),

        new("Photo exhibition: cities of our exchange", AnnaEmail, ProjectCategory.Creative, ProjectStatus.InProgress, 60, 7,
            ["Photography & video", "Copywriting", "Web development"],
            "Art students collect photos from Erasmus students of the cities they live in and turn them into an " +
            "exhibition with short texts. We need help with photography, writing and a small website.",
            [],
            []),

        new("Start-up legal check for student founders", BenEmail, ProjectCategory.Business, ProjectStatus.Completed, -5, 30,
            ["Legal advice", "Business plan", "Data analysis"],
            "Law students prepared a checklist that helps student founders choose a company form and write simple " +
            "terms and conditions. The pilot is finished; we now analyse the feedback.",
            [],
            []),

        // New demo projects from different study fields
        new("Indie game: Drava Runner", "kacper@skillpledge.test", ProjectCategory.Tech, ProjectStatus.Open, 40, 2,
            ["Marketing", "Graphic design", "Social media", "Business plan"],
            "A pixel-art runner game set along the Drava river in Osijek. The game works – now we need a launch: " +
            "a trailer, a store page, artwork and a small business plan for selling it on Steam.",
            [new("luka@skillpledge.test", "Marketing", 12, "I will plan the launch campaign and the store page texts.", PledgeStatus.Accepted, 1),
             new("marta@skillpledge.test", "Graphic design", 15, "I can draw the key art and the Steam capsule images.", PledgeStatus.Pending, 0)],
            [new("zuzana@skillpledge.test", "Is there a demo build? I could record gameplay for the trailer.", 30),
             new("kacper@skillpledge.test", "Yes! I will share a link with everyone who pledges.", 28)]),

        new("Advent music festival on the Drava", "luka@skillpledge.test", ProjectCategory.Event, ProjectStatus.Open, 21, 4,
            ["Social media", "Photography & video", "Financial planning", "Legal advice"],
            "A one-evening student music festival in Tvrđa during Advent, with local bands and food stands. " +
            "We need help with the budget, permits, photos and the social media campaign.",
            [new("zuzana@skillpledge.test", "Photography & video", 8, "I will film the evening and cut a 60-second aftermovie.", PledgeStatus.Accepted, 3),
             new("ioana@skillpledge.test", "Financial planning", 6, "I can make the festival budget and a ticket-price plan.", PledgeStatus.Accepted, 2),
             new(BenEmail, "Social media", 5, "Instagram stories and a countdown – count me in.", PledgeStatus.Pending, 0)],
            [new(AnnaEmail, "Do you need volunteers at the door too?", 10)]),

        new("Slavonia hidden-gems tourism startup", "ioana@skillpledge.test", ProjectCategory.Business, ProjectStatus.Open, 35, 5,
            ["Web development", "UX design", "Marketing", "Copywriting"],
            "A booking website for small family farms and wineries in Slavonia that tourists never find. " +
            "We have the partners – we need a website, good texts and a launch plan.",
            [new("kacper@skillpledge.test", "Web development", 20, "I can build the booking pages in ASP.NET Core.", PledgeStatus.Accepted, 3),
             new("zuzana@skillpledge.test", "Copywriting", 6, "I will write the stories behind each farm.", PledgeStatus.Pending, 1)],
            []),

        new("Second-hand textbook exchange", AnnaEmail, ProjectCategory.Social, ProjectStatus.Open, 6, 6,
            ["Web development", "Data analysis", "Social media"],
            "Textbooks are expensive. We want a simple exchange where students sell or swap their old books " +
            "on campus – and data on which books are needed most.",
            [new("kacper@skillpledge.test", "Web development", 10, "A simple listing page is a weekend job – I am in.", PledgeStatus.Pending, 1),
             new(BenEmail, "Data analysis", 4, "I will analyse the survey about which books students need.", PledgeStatus.Accepted, 2)],
            []),

        new("Podcast: studying abroad in Europe", "zuzana@skillpledge.test", ProjectCategory.Creative, ProjectStatus.Open, 28, 3,
            ["Photography & video", "Copywriting", "Marketing"],
            "A podcast where Erasmus students from different countries tell what surprised them abroad. " +
            "We need cover art, episode texts and someone to grow the audience.",
            [new(AnnaEmail, "Marketing", 5, "I will make the launch plan and contact student unions.", PledgeStatus.Accepted, 1)],
            [new("marta@skillpledge.test", "I would love to be a guest for an episode about Krakow!", 12)]),

        new("Personal finance app for Erasmus students", BenEmail, ProjectCategory.Tech, ProjectStatus.Open, 50, 8,
            ["Financial planning", "Mobile development", "UX design", "Legal advice"],
            "A mobile app that helps exchange students track their grant, rent and daily costs in different " +
            "currencies. The prototype exists; we need finance rules, UX and a privacy check.",
            [new("ioana@skillpledge.test", "Financial planning", 10, "I will define the budget categories and saving tips.", PledgeStatus.Accepted, 5),
             new("marta@skillpledge.test", "UX design", 8, "I can redesign the main screens.", PledgeStatus.Accepted, 4)],
            []),

        new("Green campus: zero-waste week", "marta@skillpledge.test", ProjectCategory.Social, ProjectStatus.Open, 3, 9,
            ["Marketing", "Graphic design", "Data analysis"],
            "A week of workshops, repair cafés and a clothes swap to cut waste on campus. " +
            "We need posters, a campaign and someone to measure how much waste we saved.",
            [new("luka@skillpledge.test", "Marketing", 6, "I will run the campaign on campus and online.", PledgeStatus.Accepted, 6),
             new(BenEmail, "Data analysis", 3, "I can count the waste before and after.", PledgeStatus.Declined, 5)],
            []),

        new("Pitch-deck workshop for student start-ups", "ioana@skillpledge.test", ProjectCategory.Education, ProjectStatus.InProgress, 45, 12,
            ["Business plan", "Graphic design", "Copywriting"],
            "A hands-on workshop where student founders turn their idea into a ten-slide pitch deck. " +
            "We need a business-plan coach, a designer for the template and clear example texts.",
            [new(AnnaEmail, "Business plan", 6, "I will coach the teams on their business model canvas.", PledgeStatus.Accepted, 10)],
            [])
    ];

    // Skills each demo student offers on their profile
    private static readonly Dictionary<string, string[]> StudentSkills = new()
    {
        [AnnaEmail] = ["Marketing", "Business plan", "Graphic design"],
        [BenEmail] = ["Web development", "Data analysis", "Social media", "Mobile development"],
        ["luka@skillpledge.test"] = ["Marketing", "Social media", "Business plan"],
        ["zuzana@skillpledge.test"] = ["Photography & video", "Copywriting", "Social media"],
        ["kacper@skillpledge.test"] = ["Web development", "Mobile development", "Data analysis"],
        ["ioana@skillpledge.test"] = ["Financial planning", "Business plan", "Data analysis"],
        ["marta@skillpledge.test"] = ["Graphic design", "UX design", "Photography & video"]
    };

    // Hours needed per skill for the demo projects (skills without hours have no goal)
    private static readonly Dictionary<string, (string Skill, int Hours)[]> ProjectGoals = new()
    {
        ["Campus food-waste app"] = [("UX design", 25), ("Mobile development", 30), ("Marketing", 10)],
        ["Student budget coaching sessions"] = [("Financial planning", 15), ("Graphic design", 10)],
        ["Photo exhibition: cities of our exchange"] = [("Photography & video", 20), ("Copywriting", 8), ("Web development", 12)],
        ["Start-up legal check for student founders"] = [("Legal advice", 10), ("Business plan", 8), ("Data analysis", 6)],
        ["Indie game: Drava Runner"] = [("Marketing", 20), ("Graphic design", 30), ("Social media", 10)],
        ["Advent music festival on the Drava"] = [("Social media", 10), ("Photography & video", 8), ("Financial planning", 8), ("Legal advice", 6)],
        ["Slavonia hidden-gems tourism startup"] = [("Web development", 30), ("UX design", 15), ("Marketing", 10), ("Copywriting", 10)],
        ["Second-hand textbook exchange"] = [("Web development", 15), ("Data analysis", 5)],
        ["Podcast: studying abroad in Europe"] = [("Photography & video", 15), ("Copywriting", 10), ("Marketing", 8)],
        ["Personal finance app for Erasmus students"] = [("Financial planning", 10), ("Mobile development", 30), ("UX design", 12)],
        ["Green campus: zero-waste week"] = [("Marketing", 8), ("Graphic design", 6), ("Data analysis", 6)],
        ["Pitch-deck workshop for student start-ups"] = [("Business plan", 10), ("Graphic design", 8), ("Copywriting", 6)]
    };

    // Owners asking students for help: (project, asked student, skill, message, status, days ago)
    private static readonly (string Project, string ToEmail, string Skill, string Message, HelpRequestStatus Status, int DaysAgo)[] DemoRequests =
    [
        ("Indie game: Drava Runner", AnnaEmail, "Business plan",
            "Hi Anna! We want to sell the game on Steam next spring. Could you help us with a simple business plan?", HelpRequestStatus.Pending, 0),
        ("Campus food-waste app", "kacper@skillpledge.test", "Mobile development",
            "Your work on Drava Runner looks great – would you help us build the first version of the app?", HelpRequestStatus.Pending, 1),
        ("Campus food-waste app", "marta@skillpledge.test", "UX design",
            "We need someone who can make the ordering screens simple. Interested?", HelpRequestStatus.Pending, 1),
        ("Green campus: zero-waste week", BenEmail, "Data analysis",
            "We found a new way to measure the waste. Do you want to help with the numbers after all?", HelpRequestStatus.Pending, 2),
        ("Personal finance app for Erasmus students", "kacper@skillpledge.test", "Mobile development",
            "Could you help with the Android version?", HelpRequestStatus.Declined, 6)
    ];

    // News posts by project owners: (project title, update title, text, days ago)
    private static readonly (string Project, string Title, string Text, int DaysAgo)[] DemoUpdates =
    [
        ("Indie game: Drava Runner", "The demo build is ready",
            "Everyone who pledged can now play the first two levels. Thanks for the feedback so far – the jump feels much better now!", 1),
        ("Indie game: Drava Runner", "We picked our art style",
            "After a vote with the team we go for a warm, autumn colour palette inspired by the Drava at sunset.", 2),
        ("Advent music festival on the Drava", "Three bands confirmed",
            "Three student bands from Osijek confirmed their slot. The city also gave us the square in Tvrđa for the evening!", 2),
        ("Campus food-waste app", "First cafeteria on board",
            "The cafeteria at the main campus agreed to test the app for two weeks in January.", 1),
        ("Personal finance app for Erasmus students", "New currency converter",
            "Thanks to Ioana's budget categories the app now converts costs between euro, złoty and lei automatically.", 3)
    ];

    // Projects demo students saved for later: (e-mail, project title)
    private static readonly (string Email, string Project)[] DemoSaved =
    [
        (AnnaEmail, "Indie game: Drava Runner"),
        (AnnaEmail, "Advent music festival on the Drava"),
        (BenEmail, "Slavonia hidden-gems tourism startup"),
        (BenEmail, "Podcast: studying abroad in Europe")
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        // Skills (by name)
        var skills = await db.Skills.ToDictionaryAsync(s => s.Name);
        foreach (var name in SkillNames.Where(n => !skills.ContainsKey(n)))
        {
            var skill = new Skill { Name = name };
            db.Skills.Add(skill);
            skills[name] = skill;
        }

        // Demo students (by e-mail)
        var users = new Dictionary<string, IdentityUser>();
        foreach (var student in Students)
        {
            users[student.Email] = await GetOrCreateUserAsync(userManager, student.Email);
        }

        // Profiles (one per demo student)
        var userIdsWithProfile = await db.StudentProfiles.Select(p => p.UserId).ToListAsync();
        foreach (var student in Students.Where(s => !userIdsWithProfile.Contains(users[s.Email].Id)))
        {
            db.StudentProfiles.Add(new StudentProfile
            {
                UserId = users[student.Email].Id,
                DisplayName = student.Name,
                University = student.University,
                StudyField = student.StudyField,
                Country = student.Country,
                Bio = student.Bio
            });
        }

        // Projects with their pledges and comments (by title)
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTime.UtcNow;
        var existingTitles = await db.Projects.Select(p => p.Title).ToListAsync();

        foreach (var demo in Projects.Where(p => !existingTitles.Contains(p.Title)))
        {
            var project = new Project
            {
                Title = demo.Title,
                Description = demo.Description,
                Deadline = today.AddDays(demo.DeadlineInDays),
                Status = demo.Status,
                Category = demo.Category,
                CreatedAt = now.AddDays(-demo.CreatedDaysAgo),
                OwnerId = users[demo.OwnerEmail].Id,
                SkillsNeeded = demo.Skills.Select(n => skills[n]).ToList()
            };
            db.Projects.Add(project);

            foreach (var pledge in demo.Pledges)
            {
                db.Pledges.Add(new Pledge
                {
                    Project = project,
                    UserId = users[pledge.Email].Id,
                    Skill = skills[pledge.Skill],
                    Hours = pledge.Hours,
                    Message = pledge.Message,
                    Status = pledge.Status,
                    CreatedAt = now.AddDays(-pledge.DaysAgo).AddHours(-1)
                });
            }

            foreach (var comment in demo.Comments)
            {
                db.Comments.Add(new Comment
                {
                    Project = project,
                    UserId = users[comment.Email].Id,
                    Text = comment.Text,
                    CreatedAt = now.AddHours(-comment.HoursAgo)
                });
            }
        }

        // Older demo projects were created before categories existed: give them their category
        var uncategorized = await db.Projects.Where(p => p.Category == ProjectCategory.Other).ToListAsync();
        foreach (var project in uncategorized)
        {
            var demo = Projects.FirstOrDefault(d => d.Title == project.Title);
            if (demo is not null)
            {
                project.Category = demo.Category;
            }
        }

        await db.SaveChangesAsync();

        // ---- Top-up for skills on profiles, hours goals, updates and saved projects ----

        // Skills on the demo profiles (only when the profile has none yet)
        var profiles = await db.StudentProfiles.Include(p => p.Skills).ToListAsync();
        foreach (var profile in profiles.Where(p => p.Skills.Count == 0))
        {
            var email = users.FirstOrDefault(u => u.Value.Id == profile.UserId).Key;
            if (email is not null && StudentSkills.TryGetValue(email, out var skillNames))
            {
                profile.Skills.AddRange(skillNames.Where(skills.ContainsKey).Select(n => skills[n]));
            }
        }

        // Hours per skill and updates for the demo projects
        var demoTitles = ProjectGoals.Keys.ToList();
        var demoProjects = await db.Projects
            .Include(p => p.SkillsNeeded)
            .Include(p => p.SkillGoals)
            .Include(p => p.Updates)
            .Where(p => demoTitles.Contains(p.Title))
            .AsSplitQuery()
            .ToListAsync();

        foreach (var project in demoProjects)
        {
            if (project.SkillGoals.Count == 0)
            {
                foreach (var (skillName, hours) in ProjectGoals[project.Title])
                {
                    if (project.SkillsNeeded.FirstOrDefault(s => s.Name == skillName) is { } skill)
                    {
                        project.SkillGoals.Add(new ProjectSkillGoal { SkillId = skill.Id, Hours = hours });
                    }
                }
            }

            if (project.Updates.Count == 0)
            {
                foreach (var update in DemoUpdates.Where(u => u.Project == project.Title))
                {
                    project.Updates.Add(new ProjectUpdate
                    {
                        Title = update.Title,
                        Text = update.Text,
                        CreatedAt = now.AddDays(-update.DaysAgo)
                    });
                }
            }
        }

        // Pledges for the in-progress and completed demo projects, so the track record shows finished work
        var extraPledges = new (string Project, string Email, string Skill, int Hours, string Message)[]
        {
            ("Start-up legal check for student founders", "ioana@skillpledge.test", "Business plan", 8, "I checked the business-plan part of the checklist."),
            ("Start-up legal check for student founders", "kacper@skillpledge.test", "Data analysis", 6, "I analysed the feedback survey."),
            ("Photo exhibition: cities of our exchange", "zuzana@skillpledge.test", "Photography & video", 10, "I will photograph Trnava and edit the series."),
            ("Pitch-deck workshop for student start-ups", "marta@skillpledge.test", "Graphic design", 5, "I design the pitch-deck template.")
        };
        foreach (var extra in extraPledges)
        {
            var project = demoProjects.FirstOrDefault(p => p.Title == extra.Project);
            var userId = users[extra.Email].Id;
            if (project is not null && skills.TryGetValue(extra.Skill, out var skill)
                && !await db.Pledges.AnyAsync(p => p.ProjectId == project.Id && p.UserId == userId))
            {
                db.Pledges.Add(new Pledge
                {
                    ProjectId = project.Id,
                    UserId = userId,
                    SkillId = skill.Id,
                    Hours = extra.Hours,
                    Message = extra.Message,
                    Status = PledgeStatus.Accepted,
                    CreatedAt = now.AddDays(-12)
                });
            }
        }

        // Saved projects
        if (!await db.SavedProjects.AnyAsync())
        {
            foreach (var (email, title) in DemoSaved)
            {
                var project = demoProjects.FirstOrDefault(p => p.Title == title);
                if (project is not null)
                {
                    db.SavedProjects.Add(new SavedProject { UserId = users[email].Id, ProjectId = project.Id });
                }
            }
        }

        // Help requests (only when there are none yet)
        if (!await db.HelpRequests.AnyAsync())
        {
            foreach (var request in DemoRequests)
            {
                var project = demoProjects.FirstOrDefault(p => p.Title == request.Project);
                if (project is not null && skills.TryGetValue(request.Skill, out var skill))
                {
                    db.HelpRequests.Add(new HelpRequest
                    {
                        ProjectId = project.Id,
                        FromUserId = project.OwnerId,
                        ToUserId = users[request.ToEmail].Id,
                        SkillId = skill.Id,
                        Message = request.Message,
                        Status = request.Status,
                        CreatedAt = now.AddDays(-request.DaysAgo).AddHours(-2)
                    });
                }
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task<IdentityUser> GetOrCreateUserAsync(UserManager<IdentityUser> userManager, string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, DemoPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not create demo user {email}: {errors}");
        }

        return user;
    }
}
