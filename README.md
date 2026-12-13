# SkillPledge

**SkillPledge is a crowdfunding platform where students back each other's projects with their knowledge and time instead of money.**

Students post projects that need skills, and students from other fields back them with knowledge and time instead of money.
A pledge is one skill plus a number of hours offered to a project.

## Our product goal

By the end of the week, any student can post a project, find projects where their skills are useful and pledge hours to them.

## Team

| Name | University | Study field | Role |
|---|---|---|---|
| | | | Product owner |
| | | | Developer |
| | | | Developer |
| | | | UX & design |
| | | | Business & pitch |
| | | | |

Scrum Master (all teams): Ena Matanović, EFOS

## Backlog

| # | User story | MoSCoW | Sprint |
|---|---|---|---|
| US1 | Register and log in ✅ | Must | S1 |
| US2 | Post a project ✅ | Must | S2 |
| US3 | Browse open projects ✅ | Must | S1 |
| US4 | Edit or delete my project ✅ | Must | S2 |
| US5 | Offer knowledge – pledge ✅ | Should | S2 |
| US6 | Skills covered progress ✅ | Should | S2 |
| US7 | Search by skill ✅ | Could | S3 |
| US8 | My projects and pledges ✅ | Could | S3 |

Won't have this time: money payments, chat, mobile app, ratings.

## Sprint 2 – CRUD and pledges

| Page | Rules |
|---|---|
| `/Projects/Create` | Logged-in users only · title, description and at least one skill required · deadline in the future |
| `/Projects` and `/Projects/Details/{id}` | Everyone can browse · search by title/description, filter by skill |
| `/Projects/Edit/{id}` | Only the owner · can also change the status |
| `/Projects/Delete/{id}` | Only the owner · confirmation page · its pledges are deleted too |
| `/Pledges/Create?projectId={id}` | Offer a skill the project needs + hours (1–200) + message · not your own project · only Open projects |
| Withdraw | Only your own pledge, on the project page |

"X of Y skills covered" progress bar on the list and the project page; covered skills are marked with ✓.
No database changes in Sprint 2, so no new migration.

## Sprint 3 – final version

**QA – bugs fixed**
- No pledges after the project deadline (button hidden and checked on the server)
- No duplicate pledges: one student offers a skill to a project only once
- When editing, the deadline cannot be moved into the past
- Friendly "Page not found" page and a friendlier error page

**Refactoring**
- Project rules (deadline passed, days left, skills covered, total hours) in one place: `Models/ProjectRules.cs`
- Shared partial views: `_SkillChips`, `_DeadlineInfo`, `_SkillsProgress`

**Finishing touches**
- **My SkillPledge** (`/Dashboard`): my projects with progress, the knowledge I offered, hour totals
- Home page with live numbers and the newest open projects
- "12 days left" on every project (orange in the last week, red when passed)
- Sort projects: newest, deadline soonest, most pledges
- [TESTING.md](TESTING.md): QA checklist and bug report template · [PROMPTS.md](PROMPTS.md): AI prompts

**Extra features**
- **Recommended for you** on My SkillPledge: open projects that need skills you have offered before
- **Most wanted skills** on the home page: the skills open projects still need, each linking to those projects
- **Share a project**: copy link, WhatsApp and LinkedIn buttons on the project page

No database changes in Sprint 3, so no new migration.

## After Sprint 3 – profiles, categories and more

| Feature | What it does |
|---|---|
| **Student profiles** | Name, university, study field, country and bio (`/Profiles/Edit`); public profile page with projects and knowledge given; names instead of e-mails everywhere |
| **Project categories** | Tech, Business, Creative, Social, Event, Education – chosen in the form, shown on every card, filter on the projects list |
| **Project covers** | Automatic coloured cover with the category icon on cards and the project page |
| **Pledge status** | New pledges are *Pending*; the owner accepts or declines them. Only accepted pledges count for the progress bar, hours and Top helpers |
| **Questions & comments** | Logged-in students ask questions under a project; the author or the owner can delete them |
| **Top helpers** | Home page: the 5 students with the most accepted hours |
| **Realistic demo data** | 7 international students (fictional) with profiles, 12 projects from different fields, 17 pledges, comments – added to existing databases too ("top-up" seeder) |
| **Character counter & empty states** | "120 / 2000" under long text fields; friendly empty screens |
| **Dark mode** | 🌙 / ☀️ button in the menu, remembered in the browser |
| **Track bar** | "X projects supported · Y finished" for the whole platform (home), each student (profile) and me (My SkillPledge) |
| **Project pictures** | Optional upload (JPG/PNG/WebP/GIF/AVIF, max 2 MB) when posting or editing a project; stored as a file in `wwwroot/uploads/projects`, no database column |
| **Help & support** | `/Home/Help`: FAQ and contact / bug-report links |
| **Social media** | Instagram, LinkedIn, TikTok and YouTube links in the footer (replace them with your team's accounts) |

| **Hero reveal effect** | On the home page, soft blobs follow the mouse and reveal a lime-tinted Osijek map behind the headline (inspired by the Lando Norris site). Replace `wwwroot/images/hero-reveal.webp` to show another picture |
| **Design polish** | Project page in two columns with a sticky sidebar, pledges as cards with Accept/Decline, skill chips, live preview and picture preview in the project form, hours slider, styled Login/Register, pop-up messages, phone layout |

Not added on purpose: sorting by payment currency – SkillPledge is about knowledge and time, money payments are a *Won't have*.

**Database:** this adds the tables `StudentProfiles` and `Comments` and the columns `Projects.Category` and `Pledges.Status`.
Migration: `Add-Migration AddProfilesCategoriesPledgeStatusComments -OutputDir Data/Migrations`. Existing projects get the category *Other* (the demo ones get their real category) and existing pledges get *Accepted*.

## Big upgrade – "best website" round

| Feature | What it does |
|---|---|
| **Save for later ♡** | Heart button on every project card and the project page; saved projects appear under *Saved for later* on My SkillPledge |
| **Hours goal** | Optional "Hours needed" when posting a project – like the money goal of a crowdfunding campaign. Bar "20 / 60 h · 33 %" on cards and the project page (only accepted hours count) |
| **Project updates** | The owner posts short news ("First cafeteria on board") on a timeline on the project page and can delete them |
| **Students page** | `/Students`: all students with flag, university, skills and hours given; search, filter by skill and country |
| **Skills on profiles** | Students pick the skills they offer in *Edit profile*; *Recommended for you* now uses them too; click a skill pill to find students with that skill |
| **New home page** | Big hero, two moving tickers, manifesto that lights up word by word while scrolling, count-up numbers, *How it works*, category tiles, newest projects carousel (arrows, drag, keyboard), countries, real comments from the community, lime call-to-action band |
| **Motion & design (Lando Norris–inspired)** | Short intro screen once per visit, scroll progress line, header that hides when scrolling down, headings that slide in word by word, cards that fade up, custom cursor on laptops, magnetic buttons, light film grain, big footer with a giant SKILLPLEDGE. wordmark, smooth page transitions, full-screen phone menu. Everything is switched off when the computer asks for *reduced motion* |
| **More demo data** | Goals, updates, saved projects and profile skills for the demo students; the finished demo projects now have accepted pledges, so the track record shows finished projects |

**Database:** this adds the tables `SavedProjects`, `ProjectUpdates` and `ProfileSkills` and the column `Projects.HoursGoal` (empty for existing projects).
Migration: `Add-Migration AddSavedUpdatesGoalsProfileSkills -OutputDir Data/Migrations`.

## Interactions round – help requests, hours per skill, new pledge page

| Feature | What it does |
|---|---|
| **Ask a student for help** | "🙋 Ask for help" on every student card and profile: choose one of your open projects, the skill (★ = the student offers it) and a message. The student sees the request on My SkillPledge (and a lime number in the menu), and answers by pledging that skill or declining. You follow your requests under *Requests you sent* and can cancel them while they wait |
| **Find a student from your project** | On your project page each skill has *Find a student →*: the Students page opens filtered on that skill, ready to ask for help for that project |
| **Hours per skill (optional)** | The single "hours needed" field is replaced by an optional number per chosen skill (e.g. 30 h Mobile development, no hours for Marketing). The project page shows a bar per skill; cards show the total |
| **New "Offer your knowledge" page** | Three steps (skill tiles with the hours each skill still needs, a big hours counter with slider and quick choices, a message) and a live "ticket" that shows your pledge before you send it. A hint tells you how much of the skill your hours cover |
| **Hover animations instead of the "View" cursor** | Cards tilt in 3D towards the mouse with a soft lime light, titles get a lime underline, buttons get a light sweep; the cursor stays a small dot and ring |
| **More motion on every page** | Big outlined word behind the page titles that moves while you scroll, eyebrow lines that draw in, blocks that fade in on every page, sidebars that slide in, a skills ticker on Projects |

**Database:** this adds the tables `ProjectSkillGoals` and `HelpRequests` and removes the column `Projects.HoursGoal` (the demo projects get hours per skill from the seeder).
Migration: `Add-Migration AddHelpRequestsAndSkillGoals -OutputDir Data/Migrations`.

## Demo video on the login page

Under the login card there is a **▶ Watch the demo** button. It opens a pop-up with a 3-minute screen recording of the real site (mouse, typing and captions): home page, browsing projects, a project page, logging in, offering knowledge, saving projects, finding students, asking for help, accepting a pledge, posting a project and dark mode. Chapters next to the video jump to each part.

- Files: `wwwroot/media/skillpledge-demo.mp4` (H.264, about 8 MB) and `skillpledge-demo-poster.jpg`
- Button and player: `Views/Shared/_DemoVideo.cshtml` (chapter times are listed there), shown from `_Layout.cshtml` on the login page only

## How to run

### Windows lab computer

1. Open `SkillPledge.slnx` in Visual Studio 2026.
2. LocalDB needs the Visual Studio workload **Data storage and processing** (Visual Studio Installer → Modify).
3. Press **F5**. The app uses LocalDB (`appsettings.json`). In Development it applies the migrations and adds demo data on the first start.

Demo accounts (local demo data only): `anna@skillpledge.test` and `ben@skillpledge.test`, password in `Data/DbSeeder.cs`.

### Mac

1. Start SQL Server in Docker (on Apple Silicon, turn on Rosetta in Docker Desktop):

   ```zsh
   docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=[PASSWORD]' \
     -p 1433:1433 --name skillpledge-sql -d mcr.microsoft.com/mssql/server:2022-latest
   ```

2. Store the connection string in .NET user secrets (never in `appsettings.json`). Run this in the folder `SkillPledge` (where the `.csproj` is):

   ```zsh
   dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=localhost,1433;Database=SkillPledge;User Id=sa;Password=[PASSWORD];TrustServerCertificate=True'
   dotnet user-secrets list
   ```

3. Run the app:

   ```zsh
   dotnet run --launch-profile https
   ```

Replace `[PASSWORD]` with your own strong password (at least 8 characters with upper case, lower case, a digit and a symbol).

### Common problems

| Problem | Fix |
|---|---|
| Cannot connect to the database | Windows: install the workload "Data storage and processing", then run `sqllocaldb start mssqllocaldb`. Mac: check that the container runs (`docker ps`) and that the user secret is set (`dotnet user-secrets list`). |
| Tables are missing (`Invalid object name 'Projects'`) | A migration is missing or not applied. Package Manager Console: `Update-Database`, or `dotnet ef database update`. If the model changed: `Add-Migration <Name> -OutputDir Data/Migrations` first. |
| Port already in use | Stop the other running copy of the app (or the other Docker container on 1433), or change `applicationUrl` in `Properties/launchSettings.json`. |

## Where we used AI

| Where | AI assistant | What it did | What we did |
|---|---|---|---|
| Sprint 1 – foundation | Claude (Anthropic) | Wrote `.github/copilot-instructions.md` (team rules for Copilot), the models `Project`, `Skill`, `Pledge`, the `ApplicationDbContext` relationships, `DbSeeder` with demo data and the first Projects pages ("Plan B" from AGENT_PROMPTS.md) | Created the migration `AddSkillPledgeDomain` in Visual Studio, ran the app and checked every acceptance criterion of US1 and US3 in the browser |
| Sprint 1 – README | Claude | Wrote the "How to run" section, the backlog table and this README | Checked and edited the texts |
| Sprint 2 – CRUD and pledges | Claude | Wrote Create / Edit / Delete with view models, the owner checks, `PledgesController`, the skills-covered progress bar, search and filter | Tested the full path in the browser: post, edit, pledge, withdraw, delete |
| After Sprint 3 – profiles, categories, pledge status, comments, dark mode | Claude | Wrote the models, controllers, views, CSS and the top-up demo data | Created the migration in Visual Studio and tested every feature |
| Sprint 3 – QA and polish | Claude | Fixed rule gaps (deadline, duplicate pledges), added `ProjectRules.cs`, My SkillPledge, the home page numbers, sorting, the friendly 404 page and `TESTING.md` | Tested with `TESTING.md` |
| Setup and debugging | Claude | Explained the Visual Studio workloads, Git in Visual Studio and why the migration command failed | Followed the steps and reported the errors |

**How we worked with AI:** every change went through a pull request, was built and tested in Visual Studio before merging, and we asked for explanations of code we did not understand. Prompts that worked well are in [PROMPTS.md](PROMPTS.md).
