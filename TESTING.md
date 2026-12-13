# SkillPledge – QA test checklist (Sprint 3)

Run the app in Visual Studio (F5) with the demo data. Mark every test ✅ (pass) or ❌ (fail). For every ❌, write a bug report (template at the bottom).

**Demo accounts** (local demo data only): `anna@skillpledge.test` and `ben@skillpledge.test`, password `Demo123!`.
Tip: use a normal window for Anna and a private window for Ben.

Tester: ______________ Date: ______________ Computer: ______________

## 1. Start and home page

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 1.1 | Press F5 on a computer with no SkillPledge database | App starts, database and demo data are created | |
| 1.2 | Open the home page | Live numbers: projects, open projects, pledges, hours | |
| 1.3 | Look at "Newest open projects" | Up to 3 open projects, newest first, no projects with a passed deadline | |
| 1.4 | Not logged in, look at the menu | Home, Projects, Privacy, Register, Login – no "My SkillPledge" | |

## 2. Register and log in (US1)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 2.1 | Register with a new e-mail and `Test123!` | Logged in at once, menu shows "Hello, <e-mail>" | |
| 2.2 | Register again with the same e-mail | Error: the e-mail is already taken | |
| 2.3 | Register with the password `abc` | Error about the password rules | |
| 2.4 | Log in as Anna with a wrong password | "Invalid login attempt.", still logged out | |
| 2.5 | Log in as Anna with `Demo123!` | Logged in, "My SkillPledge" appears in the menu | |
| 2.6 | Click Logout | Logged out, Register and Login are back | |

## 3. Browse, search, filter and sort (US3, US7)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 3.1 | Open Projects | Cards with title, status, owner, deadline, "X days left", skills, progress bar | |
| 3.2 | Search for `app` | Only projects with "app" in the title or description | |
| 3.3 | Search for `zzzz` | "No projects found" – no error | |
| 3.4 | Filter by skill "Marketing" | Only projects that need Marketing | |
| 3.5 | Sort by "Deadline soonest" | Earliest deadline first | |
| 3.6 | Sort by "Most pledges" | Project with the most pledges first | |
| 3.7 | Click ✕ next to Search | Search, filter and sort are reset | |
| 3.8 | Look at a project in its last week | "X days left" is orange | |
| 3.9 | Look at "Start-up legal check" (demo data) | "Deadline passed" in red | |

## 4. Create, edit and delete a project (US2, US4)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 4.1 | Logged out, open `/Projects/Create` | Redirected to the login page | |
| 4.2 | As Anna, post a project with title, description, future deadline and 2 skills | Success message, project page opens, status Open | |
| 4.3 | Post a project with an empty title | Error under Title, nothing saved | |
| 4.4 | Post a project without any skill | "Choose at least one skill." | |
| 4.5 | Post a project with today or a past date as deadline | "The deadline must be in the future." | |
| 4.6 | As Anna, edit the project, change the title and set status to In progress | Success message, new title and badge shown | |
| 4.7 | Edit the project and move the deadline into the past | "The deadline cannot be moved into the past." | |
| 4.8 | As Ben, open `/Projects/Edit/<id of Anna's project>` | Access denied | |
| 4.9 | As Ben, open `/Projects/Delete/<id of Anna's project>` | Access denied | |
| 4.10 | As Anna, delete a project that has pledges | Confirmation page shows the number of pledges; after Yes the project and its pledges are gone | |

## 5. Pledges (US5, US6)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 5.1 | As Ben, open Anna's open project and click "Offer your knowledge" | Form with only the skills the project needs | |
| 5.2 | Pledge a skill with 10 hours | Success message, pledge in the table, skill gets ✓, progress bar grows | |
| 5.3 | Pledge the same skill again | That skill is no longer in the list; forcing it gives "You have already offered this skill to this project." | |
| 5.4 | Pledge 0 or 201 hours | "Hours must be between 1 and 200." | |
| 5.5 | As Anna, open your own project | No "Offer your knowledge" button | |
| 5.6 | As Anna, open `/Pledges/Create?projectId=<own project id>` | Warning "You cannot pledge to your own project." | |
| 5.7 | Set a project to Completed, then as Ben open it | No pledge button, "does not accept pledges any more" | |
| 5.8 | As Ben, edit his demo project "Start-up legal check" (deadline passed) and set the status to Open. Then as Anna open it | No pledge button ("The deadline has passed…"); the URL `/Pledges/Create?projectId=<id>` gives a warning | |
| 5.9 | As Ben, click Withdraw on your pledge | Success message, pledge gone, progress bar shrinks | |
| 5.10 | As Ben, pledge every skill of a project, then click "Offer your knowledge" | Warning "You have already offered every skill this project needs." | |

## 6. My SkillPledge (US8)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 6.1 | Logged out, open `/Dashboard` | Redirected to the login page | |
| 6.2 | As Anna, open My SkillPledge | Her projects with progress, deadline info and Edit link | |
| 6.3 | As Ben, open My SkillPledge | His pledges with project, skill, hours and total | |
| 6.4 | As Ben, withdraw a pledge on My SkillPledge | Back on My SkillPledge with a success message, totals updated | |

## 7. Extra features

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 7.1 | As a new user without pledges, open My SkillPledge | "Recommended for you" asks you to offer your knowledge once | |
| 7.2 | As Ben (pledged Marketing), open My SkillPledge after Anna posts an open project that needs Marketing | Anna's project appears under "Recommended for you" with "Matches your skills: Marketing" | |
| 7.3 | Open the home page | "Most wanted skills" shows up to 5 skills with the number of open projects that still need them | |
| 7.4 | Click a skill under "Most wanted skills" | Projects list filtered by that skill | |
| 7.5 | On a project page, click "Copy link" and paste it in a new tab | The same project page opens; the button showed "Link copied ✓" | |
| 7.6 | Click "WhatsApp" and "LinkedIn" | A new tab opens with the project link ready to share | |

## 8. Profiles, categories, pledge status, comments, dark mode

Demo students (all `Demo123!`): `anna@`, `ben@`, `luka@`, `zuzana@`, `kacper@`, `ioana@`, `marta@skillpledge.test`

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 8.1 | Open Projects | Cards show names (e.g. "Luka Horvat") instead of e-mails, and a coloured cover with a category icon | |
| 8.2 | Filter by category "Event" | Only event projects, e.g. "Advent music festival on the Drava" | |
| 8.3 | Click a student's name | Profile page with university, study field, country, bio, projects and knowledge given | |
| 8.4 | Register a new account, open My SkillPledge | "Complete your profile" hint; Edit profile saves and shows the profile | |
| 8.5 | Post a project with category "Education" | Education cover on the card and the project page | |
| 8.6 | As Ben, pledge a skill to Anna's project | Status *Pending*; the progress bar does not change yet | |
| 8.7 | As Anna, open that project | "1 waiting for you"; Accept → *Accepted*, progress bar and hours grow | |
| 8.8 | As Anna, decline a pending pledge | *Declined*; other students do not see it; Ben may offer that skill again | |
| 8.9 | As Ben, open `/Projects/Details/<Anna's project>` and post a comment | Comment appears with Ben's name; Anna sees a Delete link on it | |
| 8.10 | Post an empty comment | Warning "Write a comment first." | |
| 8.11 | Home page | "Top helpers" lists students with the most accepted hours | |
| 8.12 | Type in the project description | Counter "x / 2000" under the field, orange near the limit | |
| 8.13 | Click 🌙 in the menu, reload the page | Dark mode stays on; ☀️ switches back | |
| 8.14 | Home page, profile page and My SkillPledge | Track bar "X projects supported · Y finished · Z still running" | |
| 8.15 | Post a project with a JPG picture | The picture is the cover on the card and the project page | |
| 8.16 | Upload a .pdf or a picture over 2 MB | Error "Upload a JPG, PNG, WebP, GIF or AVIF picture." / "smaller than 2 MB", nothing saved | |
| 8.17 | Edit the project, tick "Remove the current picture" | The coloured category cover is back | |
| 8.18 | Click Help in the menu | FAQ opens and closes; "Contact support" and "Report a problem" open an e-mail | |
| 8.19 | Look at the footer | Help & support, Privacy and the social media links | |
| 8.20 | Open a project on a laptop | Two columns: story, pledge cards and comments left; sticky sidebar right with progress, "Offer your knowledge", owner and share | |
| 8.21 | As the owner, look at a pending pledge card | Yellow edge, "✓ Accept" and "Decline" on the card | |
| 8.22 | Post a project: type a title, pick a category and skills, choose a picture | The live preview card on the right changes while you type; the picture shows before you post | |
| 8.23 | Offer your knowledge: click a skill chip, move the hours slider, click "10 h" | Chip turns lime with ✓; slider and number stay the same | |
| 8.24 | Open Login and Register | Centred white card with the SkillPledge logo; no "Use another service" column | |
| 8.25 | Accept a pledge | A lime pop-up "Pledge accepted…" appears bottom right and disappears after a few seconds | |
| 8.27 | Home page: move the mouse over the dark hero | Soft lime blobs follow the mouse and reveal the Osijek map, then fade; the text stays readable | |
| 8.28 | Leave the mouse still for 3 seconds | A small blob drifts slowly on the right side of the hero | |
| 8.26 | Open the site on a phone (or browser width < 768 px, F12 → device toolbar) | Menu collapses, the project button is under the description, footer below the content | |

## 10. Saved projects, goals, updates, students and motion

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 10.1 | As Ben, click the ♡ on a project card | Heart turns lime, pop-up "Saved …"; the project is under *Saved for later* on My SkillPledge | |
| 10.2 | Click the heart again | Removed from *Saved for later* | |
| 10.3 | Not logged in, click a heart | Login page | |
| 10.4 | Post a project with "Hours needed" 50 | Bar "0 / 50 h" on the card and the project page; the live preview shows 50 | |
| 10.5 | Accept a 10-hour pledge on that project | Bar becomes "10 / 50 h · 20 %" | |
| 10.6 | As the owner, *+ Post an update* with a title and text | Update appears on top of the timeline; Delete removes it | |
| 10.7 | As another student, open the project | Updates visible, no post form and no Delete | |
| 10.8 | Click Students in the menu | Student cards with flag, university, skills and hours given, most hours first | |
| 10.9 | Filter Students by skill "Marketing" and by a country | Only matching students | |
| 10.10 | Edit profile: select skills, save | Skill pills on the profile; clicking a pill opens Students filtered by that skill | |
| 10.11 | My SkillPledge | *Recommended for you* also uses your profile skills | |
| 10.12 | Open the home page in a new tab | Short black intro with the logo, then the page; it does not come back when you click around | |
| 10.13 | Scroll down the home page | Lime line at the top grows, the header hides and comes back when scrolling up, the manifesto lights up word by word, numbers count up, cards fade in | |
| 10.14 | Newest projects carousel | Arrows, mouse drag and ← → keys move it | |
| 10.15 | Move the mouse over cards and buttons on a laptop | Round cursor grows with "View" on cards; big buttons move a little towards the mouse | |
| 10.16 | Scroll to the bottom of any page | Big footer, the giant SKILLPLEDGE. fills the width without being cut off; "Back to top" works | |
| 10.17 | Phone width, tap ☰ | Full-screen dark menu with big words; ✕ closes it | |
| 10.18 | Windows: Settings → Accessibility → Visual effects → Animation effects off | No intro, no moving tickers, everything visible straight away | |
| 10.19 | Dark mode on every page | Readable everywhere, cards dark, lime accents stay | |

## 11. Help requests, hours per skill, pledge page, hover

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 11.1 | As Anna, post a project, select 3 skills | One "hours" field appears per selected skill; the preview shows the total | |
| 11.2 | Leave one skill's hours empty, post | The project page lists all skills; only the ones with hours have a bar "0 / 30 h" | |
| 11.3 | Type 900 hours for a skill | Error "Hours per skill must be between 1 and 500, or empty." | |
| 11.4 | Edit the project, remove a skill | Its hours are gone too | |
| 11.5 | As Anna, open your project, click *Find a student →* next to a skill | Students page filtered on that skill with "Finding help for …" | |
| 11.6 | Click *Ask for help* on Ben's card | Form with your project and the skill preselected; ★ on skills Ben offers | |
| 11.7 | Send the request | Pop-up "Request sent!"; it is listed under *Requests you sent* as *Waiting* | |
| 11.8 | Ask Ben again for the same skill and project | The skill is crossed out ("asked") and cannot be chosen | |
| 11.9 | Log in as Ben | Lime number next to My SkillPledge; dark request card on My SkillPledge | |
| 11.10 | Click *Help with …* | Offer page with "Anna asked you…" banner and the skill preselected | |
| 11.11 | Pledge | The request becomes *Pledged* for Ben and for Anna | |
| 11.12 | Decline another request | *Declined*; the menu number disappears when nothing is waiting | |
| 11.13 | Offer page: click skill tiles, drag the slider, click "20 h" | Tile turns lime with ✓, big number animates, the ticket on the right changes, the hint shows how much of the skill you cover | |
| 11.14 | Hover a project or student card with the mouse | The card tilts towards the mouse with a soft lime light; no "View" text on the cursor | |
| 11.15 | Open Projects, Students, My SkillPledge, Post a project | Big outlined word behind the title that moves when you scroll; blocks fade in | |
| 11.16 | Not your project: open `/HelpRequests/Create?toUserId=nobody` | "Page not found" | |

## 12. Demo video

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 12.1 | Log out, open Login | "Watch the demo" button under the login card, with a pulsing play icon | |
| 12.2 | Click it | Dark pop-up, the video starts playing | |
| 12.3 | Click the chapter "Ask a student for help" | The video jumps there; that chapter turns lime | |
| 12.4 | Press Esc or ✕ | The pop-up closes and the video stops | |
| 12.5 | Open Register | No demo button there | |

## 9. Errors

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 9.1 | Open `/Projects/Details/99999` | Friendly "Page not found" page with links | |
| 9.2 | Open `/this/does/not/exist` | Friendly "Page not found" page | |
| 9.3 | Open `/Projects/Details/abc` | "Page not found", no crash | |

---

## Bug report template

```text
Title:            <short description>
Test case:        <number, e.g. 5.3>
Found by / date:  <name> / <date>
Severity:         Critical / High / Medium / Low
Steps to reproduce:
1.
2.
3.
Expected result:
Actual result:
Screenshot:       <attach>
Status:           Open / Fixed / Retested
```
