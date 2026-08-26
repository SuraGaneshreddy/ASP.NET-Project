using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SkillBridge.Web.Models;
namespace SkillBridge.Web.ViewModels;
public record GapItem(int SkillId,string Skill,decimal Current,decimal Required,decimal Gap,GapPriority Priority,bool IsMissing);
public record SkillGapReport(string Role,decimal GapPercentage,IReadOnlyList<GapItem> Items);
public record ReadinessBreakdown(decimal Overall,decimal Technical,decimal SoftSkills,decimal Assessments,decimal Projects,decimal Certifications,decimal Internships,decimal Resume,decimal Interview,IReadOnlyDictionary<string,string> Explanation);
public record JobMatchView(int JobId,string Title,string Company,string Location,WorkMode WorkMode,decimal Match,IReadOnlyList<string> Matching,IReadOnlyList<string> Missing,string Preparation);
public class DashboardVm { public Student Student{get;set;}=null!; public int ProfileCompletion{get;set;} public ReadinessBreakdown Readiness{get;set;}=null!; public SkillGapReport? Gaps{get;set;} public List<LearningRoadmapItem> Learning{get;set;}=[]; public List<JobMatchView> Jobs{get;set;}=[]; public List<AssessmentResult> RecentResults{get;set;}=[]; }
public class RegisterVm { [Required,MaxLength(100)] public string FullName{get;set;}=""; [Required,EmailAddress] public string Email{get;set;}=""; [Required,DataType(DataType.Password),MinLength(8)] public string Password{get;set;}=""; [DataType(DataType.Password),Compare(nameof(Password))] public string ConfirmPassword{get;set;}=""; public bool RegisterAsRecruiter{get;set;} }
public class LoginVm { [Required,EmailAddress] public string Email{get;set;}=""; [Required,DataType(DataType.Password)] public string Password{get;set;}=""; public bool RememberMe{get;set;} }
public class ProfileVm { [Required,MaxLength(30)] public string EnrollmentNumber{get;set;}=""; [Required,MaxLength(100)] public string Department{get;set;}=""; [Range(2020,2100)] public int GraduationYear{get;set;} [MaxLength(500)] public string? Bio{get;set;} public int? TargetJobRoleId{get;set;} }
public class SkillEditVm { [Required] public int SkillId{get;set;} [Range(0,100)] public decimal Proficiency{get;set;} }
public class AssessmentTakeVm { public int AssessmentId{get;set;} public string Title{get;set;}=""; public int TimeLimitMinutes{get;set;} public DateTime StartedAtUtc{get;set;} public List<QuestionTakeVm> Questions{get;set;}=[]; }
public class QuestionTakeVm { public int QuestionId{get;set;} public string Text{get;set;}=""; public int? SelectedOptionId{get;set;} public List<OptionVm> Options{get;set;}=[]; }
public record OptionVm(int Id,string Text);
public class ResumeUploadVm { [Required] public IFormFile File{get;set;}=null!; }
public class InterviewTakeVm { public int InterviewId{get;set;} public string Title{get;set;}=""; public List<InterviewAnswerVm> Answers{get;set;}=[]; }
public class InterviewAnswerVm { public int QuestionId{get;set;} public string Question{get;set;}=""; [Required,MaxLength(4000),MinLength(20)] public string Answer{get;set;}=""; }
public class AdminDashboardVm { public int Students{get;set;} public int Recruiters{get;set;} public int Jobs{get;set;} public decimal AverageReadiness{get;set;} public Dictionary<string,int> SkillGaps{get;set;}=[]; public Dictionary<string,decimal> DepartmentReadiness{get;set;}=[]; public Dictionary<string,int> DemandedSkills{get;set;}=[]; public int AssessmentsTaken{get;set;} public decimal AverageAssessment{get;set;} }
public class JobCreateVm { [Required] public int CompanyId{get;set;} [Required,MaxLength(120)] public string Title{get;set;}=""; [Required,MaxLength(3000)] public string Description{get;set;}=""; [MaxLength(100)] public string? RequiredEducation{get;set;} [Range(0,600)] public int MinimumExperienceMonths{get;set;} [Required,MaxLength(100)] public string Location{get;set;}=""; public WorkMode WorkMode{get;set;} public decimal? SalaryMin{get;set;} public decimal? SalaryMax{get;set;} [DataType(DataType.Date)] public DateTime ApplicationDeadline{get;set;} public List<int> SkillIds{get;set;}=[]; public List<decimal> MinimumProficiencies{get;set;}=[]; }
