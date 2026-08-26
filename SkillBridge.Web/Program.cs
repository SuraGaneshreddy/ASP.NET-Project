using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Data;
using SkillBridge.Web.Models;
using SkillBridge.Web.Services;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),sql=>sql.EnableRetryOnFailure()));
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(o=>{o.Password.RequiredLength=8;o.Password.RequireDigit=true;o.Password.RequireUppercase=true;o.Password.RequireNonAlphanumeric=true;o.Lockout.MaxFailedAccessAttempts=5;o.User.RequireUniqueEmail=true;}).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/Account/Login";o.AccessDeniedPath="/Account/AccessDenied";o.Cookie.Name="SkillBridge.Auth";o.Cookie.HttpOnly=true;o.Cookie.SameSite=SameSiteMode.Lax;o.ExpireTimeSpan=TimeSpan.FromHours(8);o.SlidingExpiration=true;});
builder.Services.AddControllersWithViews(o=>o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<ISkillGapService,SkillGapService>();builder.Services.AddScoped<IReadinessService,ReadinessService>();builder.Services.AddScoped<IJobMatchingService,JobMatchingService>();builder.Services.AddScoped<IRoadmapService,RoadmapService>();builder.Services.AddScoped<IInterviewEvaluator,RuleBasedInterviewEvaluator>();builder.Services.AddScoped<IResumeParser,NullResumeParser>();builder.Services.AddSingleton<IFileStorage,LocalFileStorage>();
var app=builder.Build();
if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Home/Error");app.UseHsts();}
app.UseStatusCodePagesWithReExecute("/Home/Error","?statusCode={0}");app.UseStaticFiles();app.UseRouting();app.UseAuthentication();app.UseAuthorization();app.MapControllers();app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");
await DbSeeder.SeedAsync(app.Services,builder.Configuration.GetValue<bool>("SeedDemoData"));app.Run();
public partial class Program { }
