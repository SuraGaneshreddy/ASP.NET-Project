using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Models;

namespace SkillBridge.Web.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options) {
 public DbSet<Student> Students=>Set<Student>(); public DbSet<Education> Educations=>Set<Education>(); public DbSet<Certification> Certifications=>Set<Certification>(); public DbSet<Internship> Internships=>Set<Internship>(); public DbSet<Skill> Skills=>Set<Skill>(); public DbSet<StudentSkill> StudentSkills=>Set<StudentSkill>(); public DbSet<JobRole> JobRoles=>Set<JobRole>(); public DbSet<JobRoleSkill> JobRoleSkills=>Set<JobRoleSkill>(); public DbSet<Assessment> Assessments=>Set<Assessment>(); public DbSet<Question> Questions=>Set<Question>(); public DbSet<QuestionOption> QuestionOptions=>Set<QuestionOption>(); public DbSet<AssessmentResult> AssessmentResults=>Set<AssessmentResult>(); public DbSet<StudentAnswer> StudentAnswers=>Set<StudentAnswer>(); public DbSet<Company> Companies=>Set<Company>(); public DbSet<Job> Jobs=>Set<Job>(); public DbSet<JobSkill> JobSkills=>Set<JobSkill>(); public DbSet<StudentJobMatch> StudentJobMatches=>Set<StudentJobMatch>(); public DbSet<LearningResource> LearningResources=>Set<LearningResource>(); public DbSet<LearningRoadmap> LearningRoadmaps=>Set<LearningRoadmap>(); public DbSet<LearningRoadmapItem> LearningRoadmapItems=>Set<LearningRoadmapItem>(); public DbSet<ProjectIdea> ProjectIdeas=>Set<ProjectIdea>(); public DbSet<StudentProject> StudentProjects=>Set<StudentProject>(); public DbSet<Resume> Resumes=>Set<Resume>(); public DbSet<Interview> Interviews=>Set<Interview>(); public DbSet<InterviewQuestion> InterviewQuestions=>Set<InterviewQuestion>(); public DbSet<InterviewResult> InterviewResults=>Set<InterviewResult>(); public DbSet<InterviewAnswer> InterviewAnswers=>Set<InterviewAnswer>(); public DbSet<Notification> Notifications=>Set<Notification>(); public DbSet<ReadinessSnapshot> ReadinessSnapshots=>Set<ReadinessSnapshot>();
 protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b);
  b.Entity<Student>().HasIndex(x=>x.UserId).IsUnique(); b.Entity<Student>().HasOne(x=>x.User).WithOne().HasForeignKey<Student>(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<StudentSkill>().HasKey(x=>new{x.StudentId,x.SkillId}); b.Entity<JobRoleSkill>().HasKey(x=>new{x.JobRoleId,x.SkillId}); b.Entity<JobSkill>().HasKey(x=>new{x.JobId,x.SkillId});
  b.Entity<Company>().HasOne(x=>x.OwnerUser).WithMany().HasForeignKey(x=>x.OwnerUserId).OnDelete(DeleteBehavior.SetNull);
  b.Entity<Student>().HasOne(x=>x.TargetJobRole).WithMany().HasForeignKey(x=>x.TargetJobRoleId).OnDelete(DeleteBehavior.SetNull);
  foreach(var p in b.Model.GetEntityTypes().SelectMany(t=>t.GetProperties()).Where(p=>p.ClrType==typeof(decimal)||p.ClrType==typeof(decimal?))) { p.SetPrecision(8); p.SetScale(2); } 
  b.Entity<Job>().Property(x=>x.SalaryMin).HasPrecision(18,2); b.Entity<Job>().Property(x=>x.SalaryMax).HasPrecision(18,2);
  b.Entity<StudentJobMatch>().HasIndex(x=>new{x.StudentId,x.JobId}).IsUnique();
  b.Entity<AssessmentResult>().HasIndex(x=>new{x.StudentId,x.AssessmentId,x.CompletedAt}); b.Entity<ReadinessSnapshot>().HasIndex(x=>new{x.StudentId,x.CalculatedAt});
 }
}
