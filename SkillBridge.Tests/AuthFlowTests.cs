using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkillBridge.Web.Data;
namespace SkillBridge.Tests;

/// Boots the real app in a TestServer with EF InMemory instead of SQL Server.
public class SkillBridgeFactory:WebApplicationFactory<Program> {
 static readonly string DbName="skillbridge-e2e-"+Guid.NewGuid().ToString("N");
 protected override void ConfigureWebHost(IWebHostBuilder builder) {
  builder.UseEnvironment("Development");
  builder.ConfigureAppConfiguration((_,cfg)=>cfg.AddInMemoryCollection(new Dictionary<string,string?>{{"SeedDemoData","true"}}));
  builder.ConfigureServices(services=>{
   var remove=services.Where(d=>d.ServiceType==typeof(DbContextOptions<ApplicationDbContext>)||d.ServiceType==typeof(ApplicationDbContext)).ToList();
   foreach(var d in remove)services.Remove(d);
   services.AddDbContext<ApplicationDbContext>(o=>o.UseInMemoryDatabase(DbName));
  });
 }
}

/// End-to-end authentication flow: login, dashboard, logout (with and without antiforgery token).
public class AuthFlowTests:IClassFixture<SkillBridgeFactory> {
 readonly HttpClient _client;
 public AuthFlowTests(SkillBridgeFactory factory)=>_client=factory.CreateClient(new WebApplicationFactoryClientOptions{AllowAutoRedirect=false,HandleCookies=false});

 static string TokenOf(string html)=>Regex.Match(html,"__RequestVerificationToken[^>]*value=\"([^\"]+)\"").Groups[1].Value;
 static void AddCookies(HttpResponseMessage r,IDictionary<string,string> jar){
  if(r.Headers.TryGetValues("Set-Cookie",out var values))foreach(var v in values){var nv=v!.Split(';')[0];var i=nv.IndexOf('=');jar[nv[..i]]=nv[(i+1)..];}
 }
 HttpRequestMessage Req(HttpMethod method,string url,IDictionary<string,string> jar,IDictionary<string,string>? form=null){
  var r=new HttpRequestMessage(method,url);
  if(jar.Count>0)r.Headers.Add("Cookie",string.Join("; ",jar.Select(x=>$"{x.Key}={x.Value}")));
  if(form is not null)r.Content=new FormUrlEncodedContent(form);
  return r;
 }
 async Task<Dictionary<string,string>> LoginAsDemoStudent(){
  var jar=new Dictionary<string,string>();
  var get=await _client.SendAsync(Req(HttpMethod.Get,"/Account/Login",jar));
  Assert.Equal(HttpStatusCode.OK,get.StatusCode);AddCookies(get,jar);
  var html=await get.Content.ReadAsStringAsync();
  var post=await _client.SendAsync(Req(HttpMethod.Post,"/Account/Login",jar,new Dictionary<string,string>{{"Email","student@skillbridge.local"},{"Password","Demo@12345"},{"RememberMe","false"},{"__RequestVerificationToken",TokenOf(html)}}));
  Assert.Equal(HttpStatusCode.Redirect,post.StatusCode);AddCookies(post,jar);
  Assert.Contains(jar.Keys,k=>k.StartsWith("SkillBridge.Auth"));
  return jar;
 }

 [Fact] public async Task Logout_form_has_token_and_signout_succeeds_then_locks_out() {
  var jar=await LoginAsDemoStudent();
  var dash=await _client.SendAsync(Req(HttpMethod.Get,"/Student/Dashboard",jar));
  Assert.Equal(HttpStatusCode.OK,dash.StatusCode);            // regression: dashboard must render (User include fix)
  var dashHtml=await dash.Content.ReadAsStringAsync();
  Assert.Contains("Account/Logout",dashHtml);                  // logout form present
  Assert.Contains("__RequestVerificationToken",dashHtml);      // antiforgery token embedded in the page
  var logoutToken=TokenOf(dashHtml);
  var logout=await _client.SendAsync(Req(HttpMethod.Post,"/Account/Logout",jar,new Dictionary<string,string>{{"__RequestVerificationToken",logoutToken}}));
  Assert.Equal(HttpStatusCode.Redirect,logout.StatusCode);     // must be 302, NOT 400
  AddCookies(logout,jar);                                       // real browsers honor the cookie deletion
  var after=await _client.SendAsync(Req(HttpMethod.Get,"/Student/Dashboard",jar));
  Assert.Equal(HttpStatusCode.Redirect,after.StatusCode);      // session cleared: bounced to login
  Assert.Contains("/Account/Login",after.Headers.Location!.ToString());
 }

 [Fact] public async Task Logout_without_antiforgery_token_is_rejected_with_400() {
  var jar=await LoginAsDemoStudent();
  var logout=await _client.SendAsync(Req(HttpMethod.Post,"/Account/Logout",jar)); // no token
  Assert.Equal(HttpStatusCode.BadRequest,logout.StatusCode);   // security check working as designed
 }
}
