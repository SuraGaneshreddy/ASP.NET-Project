using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Data;
using SkillBridge.Web.Models;
using SkillBridge.Web.Services;
namespace SkillBridge.Web.Controllers;
[Authorize(Roles=Roles.Student)] public class JobsController(ApplicationDbContext db,UserManager<ApplicationUser> users,IJobMatchingService matching):Controller { async Task<int> Id()=>await db.Students.Where(x=>x.UserId==users.GetUserId(User)).Select(x=>x.Id).FirstAsync();public async Task<IActionResult> Index(string? search,WorkMode? mode,int page=1){page=Math.Max(1,page);ViewBag.Search=search;ViewBag.Mode=mode;ViewBag.Page=page;var all=await matching.RecommendAsync(await Id(),search,mode);ViewBag.HasNext=all.Count>page*10;return View(all.Skip((page-1)*10).Take(10).ToList());}}
[Authorize(Roles=Roles.Student)] public class RoadmapController(ApplicationDbContext db,UserManager<ApplicationUser> users,IRoadmapService service):Controller {async Task<int> Id()=>await db.Students.Where(x=>x.UserId==users.GetUserId(User)).Select(x=>x.Id).FirstAsync();public async Task<IActionResult> Index(){var id=await Id();var r=await service.GenerateAsync(id);return View(r is null?[]:await db.LearningRoadmapItems.Include(x=>x.Resource).ThenInclude(x=>x.Skill).Where(x=>x.LearningRoadmapId==r.Id).OrderBy(x=>x.Priority).ToListAsync());}[HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Update(int id,RoadmapStatus status){var sid=await Id();var x=await db.LearningRoadmapItems.Include(x=>x.Roadmap).FirstOrDefaultAsync(x=>x.Id==id&&x.Roadmap.StudentId==sid);if(x is null)return NotFound();x.Status=status;x.CompletedAt=status==RoadmapStatus.Completed?DateTime.UtcNow:null;await db.SaveChangesAsync();TempData["Toast"]="Roadmap progress updated.";return RedirectToAction(nameof(Index));}}
