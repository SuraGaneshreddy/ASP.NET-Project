using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Data;
using SkillBridge.Web.Models;
namespace SkillBridge.Tests;
public class CatalogSeedTests {
 static ApplicationDbContext Db()=>new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
 [Fact] public async Task Catalog_seeds_50plus_roles_with_skills_and_is_idempotent() {
  await using var db=Db();
  var skills1=await DbSeeder.SeedSkillCatalogAsync(db);
  var roles1=await DbSeeder.SeedJobRoleCatalogAsync(db);
  var resources1=await DbSeeder.SeedLearningCatalogAsync(db);
  Assert.True(skills1>=60,$"Expected 60+ skills, added {skills1}");
  Assert.True(roles1>=50,$"Expected 50+ roles, added {roles1}");
  Assert.True(resources1>=20,$"Expected 20+ resources, added {resources1}");
  // Every role must define a meaningful required-skill profile.
  var roles=await db.JobRoles.Include(r=>r.RequiredSkills).ToListAsync();
  Assert.All(roles,r=>Assert.True(r.RequiredSkills.Count>=3,$"{r.Name} has too few required skills"));
  Assert.All(roles,r=>Assert.All(r.RequiredSkills,s=>Assert.InRange(s.MinimumProficiency,1,100)));
  // Second run must add nothing (safe for existing databases).
  Assert.Equal(0,await DbSeeder.SeedSkillCatalogAsync(db));
  Assert.Equal(0,await DbSeeder.SeedJobRoleCatalogAsync(db));
  Assert.Equal(0,await DbSeeder.SeedLearningCatalogAsync(db));
  Assert.Equal(roles1,await db.JobRoles.CountAsync());
 }
 [Fact] public async Task Every_role_requirement_resolves_to_a_known_skill() {
  await using var db=Db();
  await DbSeeder.SeedSkillCatalogAsync(db);
  await DbSeeder.SeedJobRoleCatalogAsync(db);
  var skills=await db.Skills.CountAsync();
  var linked=await db.Set<JobRoleSkill>().Select(x=>x.SkillId).Distinct().ToListAsync();
  var all=await db.Skills.Select(x=>x.Id).ToListAsync();
  Assert.All(linked,id=>Assert.Contains(id,all));
  Assert.True(skills>=60);
 }
}
