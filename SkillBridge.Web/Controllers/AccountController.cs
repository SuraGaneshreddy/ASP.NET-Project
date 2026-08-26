using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Web.Data;
using SkillBridge.Web.Models;
using SkillBridge.Web.ViewModels;
namespace SkillBridge.Web.Controllers;
public class AccountController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn,ApplicationDbContext db):Controller {
 [AllowAnonymous] public IActionResult Login(string? returnUrl=null){ViewBag.ReturnUrl=returnUrl;return View();}
 [HttpPost,AllowAnonymous,ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginVm vm,string? returnUrl=null){if(!ModelState.IsValid)return View(vm);var r=await signIn.PasswordSignInAsync(vm.Email,vm.Password,vm.RememberMe,true);if(r.Succeeded)return LocalRedirect(Url.IsLocalUrl(returnUrl)?returnUrl!:"/Student/Dashboard");ModelState.AddModelError("",r.IsLockedOut?"Account temporarily locked.":"Invalid email or password.");return View(vm);}
 [AllowAnonymous] public IActionResult Register()=>View(new RegisterVm());
 [HttpPost,AllowAnonymous,ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterVm vm){if(!ModelState.IsValid)return View(vm);var user=new ApplicationUser{UserName=vm.Email,Email=vm.Email,FullName=vm.FullName};var result=await users.CreateAsync(user,vm.Password);if(!result.Succeeded){foreach(var e in result.Errors)ModelState.AddModelError("",e.Description);return View(vm);}var role=vm.RegisterAsRecruiter?Roles.Recruiter:Roles.Student;await users.AddToRoleAsync(user,role);if(role==Roles.Student){db.Students.Add(new(){UserId=user.Id});await db.SaveChangesAsync();}await signIn.SignInAsync(user,false);return Redirect(role==Roles.Student?"/Student/Profile":"/Recruiter");}
 [HttpPost,Authorize,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signIn.SignOutAsync();return RedirectToAction("Index","Home");}
 [AllowAnonymous] public IActionResult AccessDenied()=>View();
}
