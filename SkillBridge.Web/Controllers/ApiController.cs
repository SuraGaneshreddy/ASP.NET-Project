using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Data;
using SkillBridge.Web.Models;
using SkillBridge.Web.Services;
namespace SkillBridge.Web.Controllers;
[ApiController,Route("api/student"),Authorize(Roles=Roles.Student)] public class StudentApiController(ApplicationDbContext db,UserManager<ApplicationUser> users,IReadinessService readiness,ISkillGapService gaps,IJobMatchingService jobs):ControllerBase {async Task<int> Id()=>await db.Students.Where(x=>x.UserId==users.GetUserId(User)).Select(x=>x.Id).FirstAsync();[HttpGet("readiness")]public async Task<IActionResult> Readiness()=>Ok(await readiness.CalculateAsync(await Id()));[HttpGet("skill-gaps")]public async Task<IActionResult> Gaps()=>Ok(await gaps.AnalyzeAsync(await Id()));[HttpGet("jobs")]public async Task<IActionResult> Jobs([FromQuery]string? search,[FromQuery]WorkMode? mode)=>Ok(await jobs.RecommendAsync(await Id(),search,mode));}
[ApiController,Route("api/admin/analytics"),Authorize(Roles=Roles.Administrators)] public class AnalyticsApiController(ApplicationDbContext db):ControllerBase {[HttpGet("readiness-trend")]public async Task<IActionResult> Trend()=>Ok(await db.ReadinessSnapshots.GroupBy(x=>x.CalculatedAt.Date).OrderBy(x=>x.Key).Select(x=>new{date=x.Key,average=x.Average(y=>y.Overall)}).ToListAsync());}
