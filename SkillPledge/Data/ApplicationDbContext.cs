using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Pledge> Pledges => Set<Pledge>();
        public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<SavedProject> SavedProjects => Set<SavedProject>();
        public DbSet<ProjectUpdate> ProjectUpdates => Set<ProjectUpdate>();
        public DbSet<ProjectSkillGoal> ProjectSkillGoals => Set<ProjectSkillGoal>();
        public DbSet<HelpRequest> HelpRequests => Set<HelpRequest>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tables first
            base.OnModelCreating(builder);

            builder.Entity<Project>(project =>
            {
                // Store the enum as readable text (Open, InProgress, Completed)
                project.Property(p => p.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                // Category as text; existing projects get "Other"
                project.Property(p => p.Category)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .HasDefaultValue(ProjectCategory.Other);

                // A user who owns projects cannot be deleted
                project.HasOne(p => p.Owner)
                    .WithMany()
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Many-to-many Project–Skill through the table ProjectSkills
                project.HasMany(p => p.SkillsNeeded)
                    .WithMany(s => s.Projects)
                    .UsingEntity<Dictionary<string, object>>(
                        "ProjectSkills",
                        right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId")
                            .OnDelete(DeleteBehavior.Restrict),
                        left => left.HasOne<Project>().WithMany().HasForeignKey("ProjectId")
                            .OnDelete(DeleteBehavior.Cascade),
                        join => join.HasKey("ProjectId", "SkillId"));
            });

            builder.Entity<Skill>()
                .HasIndex(s => s.Name)
                .IsUnique();

            builder.Entity<Pledge>(pledge =>
            {
                // Delete a project -> its pledges are deleted
                pledge.HasOne(p => p.Project)
                    .WithMany(p => p.Pledges)
                    .HasForeignKey(p => p.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Users and skills in use cannot be deleted
                pledge.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                pledge.HasOne(p => p.Skill)
                    .WithMany()
                    .HasForeignKey(p => p.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);

                pledge.ToTable(t => t.HasCheckConstraint("CK_Pledges_Hours", "[Hours] BETWEEN 1 AND 200"));

                // Status as text; pledges that existed before get "Accepted".
                // Sentinel = Accepted, so a new pledge with Pending is saved as Pending (not replaced by the default).
                pledge.Property(p => p.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .HasDefaultValue(PledgeStatus.Accepted)
                    .HasSentinel(PledgeStatus.Accepted);
            });

            builder.Entity<StudentProfile>(profile =>
            {
                // Skills a student offers: many-to-many through the table ProfileSkills
                profile.HasMany(p => p.Skills)
                    .WithMany()
                    .UsingEntity("ProfileSkills");

                // One profile per user; deleting the user deletes the profile
                profile.HasIndex(p => p.UserId).IsUnique();
                profile.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Comment>(comment =>
            {
                // Delete a project -> its comments are deleted; users with comments cannot be deleted
                comment.HasOne(c => c.Project)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(c => c.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                comment.HasOne(c => c.User)
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SavedProject>(saved =>
            {
                // A student saves a project only once
                saved.HasIndex(s => new { s.UserId, s.ProjectId }).IsUnique();

                saved.HasOne(s => s.Project)
                    .WithMany()
                    .HasForeignKey(s => s.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                saved.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProjectUpdate>(update =>
            {
                // Delete a project -> its updates are deleted
                update.HasOne(u => u.Project)
                    .WithMany(p => p.Updates)
                    .HasForeignKey(u => u.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProjectSkillGoal>(goal =>
            {
                // One goal per project and skill
                goal.HasKey(g => new { g.ProjectId, g.SkillId });

                goal.HasOne(g => g.Project)
                    .WithMany(p => p.SkillGoals)
                    .HasForeignKey(g => g.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                goal.HasOne(g => g.Skill)
                    .WithMany()
                    .HasForeignKey(g => g.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);

                goal.ToTable(t => t.HasCheckConstraint("CK_ProjectSkillGoals_Hours", "[Hours] BETWEEN 1 AND 500"));
            });

            builder.Entity<HelpRequest>(request =>
            {
                // Delete a project -> its help requests are deleted
                request.HasOne(r => r.Project)
                    .WithMany()
                    .HasForeignKey(r => r.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Users and skills in use cannot be deleted
                request.HasOne(r => r.FromUser)
                    .WithMany()
                    .HasForeignKey(r => r.FromUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                request.HasOne(r => r.ToUser)
                    .WithMany()
                    .HasForeignKey(r => r.ToUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                request.HasOne(r => r.Skill)
                    .WithMany()
                    .HasForeignKey(r => r.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);

                request.Property(r => r.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                request.HasIndex(r => new { r.ToUserId, r.Status });
            });
        }
    }
}
