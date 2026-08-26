using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Web.Models;

namespace SkillBridge.Web.Data;
public static class DbSeeder {
 public static async Task SeedAsync(IServiceProvider services,bool seedDemoData) {
  using var scope=services.CreateScope();
  var db=scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
  if(db.Database.IsRelational()) await db.Database.MigrateAsync(); else await db.Database.EnsureCreatedAsync();
  var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
  var users=scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
  foreach(var roleName in new[]{Roles.Student,Roles.Admin,Roles.Recruiter,Roles.SuperAdmin}) if(!await roles.RoleExistsAsync(roleName)) await roles.CreateAsync(new(roleName));

  // Master reference data (idempotent, seeded in every environment):
  // skills, target job roles and learning resources power dropdowns, gap analysis and roadmaps.
  await SeedSkillCatalogAsync(db);
  await SeedJobRoleCatalogAsync(db);
  await SeedLearningCatalogAsync(db);

  if(!seedDemoData) return;
  async Task<ApplicationUser> User(string email,string name,string role){var u=await users.FindByEmailAsync(email); if(u is null){u=new(){UserName=email,Email=email,EmailConfirmed=true,FullName=name}; var r=await users.CreateAsync(u,"Demo@12345"); if(!r.Succeeded) throw new InvalidOperationException(string.Join(';',r.Errors.Select(e=>e.Description))); await users.AddToRoleAsync(u,role);} return u;}
  var studentUser=await User("student@skillbridge.local","Aarav Patel",Roles.Student); var recruiter=await User("recruiter@skillbridge.local","Meera Shah",Roles.Recruiter); await User("admin@skillbridge.local","College Placement Admin",Roles.Admin); await User("superadmin@skillbridge.local","Platform Administrator",Roles.SuperAdmin);

  // Demo content is only inserted once.
  if(await db.Assessments.AnyAsync()||await db.Jobs.AnyAsync()||await db.Students.AnyAsync()) return;

  var s=await db.Skills.ToDictionaryAsync(x=>x.Name);
  var role=await db.JobRoles.FirstAsync(x=>x.Name==".NET Developer");
  var student=new Student{UserId=studentUser.Id,EnrollmentNumber="CE2026001",Department="Computer Engineering",GraduationYear=2027,Bio="Aspiring backend engineer",TargetJobRole=role,Skills=[new(){Skill=s["C#"],Proficiency=70,Level=ProficiencyLevel.Advanced,IsVerified=true},new(){Skill=s["ASP.NET Core"],Proficiency=48,Level=ProficiencyLevel.Intermediate},new(){Skill=s["SQL Server"],Proficiency=58,Level=ProficiencyLevel.Intermediate},new(){Skill=s["Communication"],Proficiency=72,Level=ProficiencyLevel.Advanced}],Educations=[new(){Institution="SkillBridge Institute of Technology",Degree="B.E. Computer Engineering",Cgpa=8.4m,StartYear=2023,EndYear=2027}],Certifications=[new(){Name="C# Fundamentals",Issuer="Microsoft Learn",IssuedOn=DateTime.UtcNow.AddMonths(-5)}],Projects=[new(){Title="Campus Placement Portal",Description="MVC placement workflow",RepositoryUrl="https://github.com/example/placement",IsCompleted=true}]}; db.Students.Add(student);
  var assessment=new Assessment{Title="C# and .NET Foundations",Skill=s["C#"],Difficulty=DifficultyLevel.Intermediate,TimeLimitMinutes=15,Questions=[Q("Which type is immutable in C#?",("string",true),("StringBuilder",false),("List",false)),Q("Which keyword enables asynchronous waiting?",("await",true),("yield",false),("lock",false)),Q("What registers a scoped service?",("AddScoped",true),("AddSingletonOnly",false),("UseService",false))]}; db.Assessments.Add(assessment);
  var company=new Company{Name="OrbitSoft Technologies",Description="Cloud-native product engineering company",Website="https://example.com",Location="Ahmedabad, Gujarat",OwnerUserId=recruiter.Id}; db.Companies.Add(company);
  db.Jobs.Add(new(){Company=company,Title="Junior .NET Developer",Description="Build REST APIs and MVC applications with a collaborative product team.",RequiredEducation="B.E./B.Tech/BCA/MCA",MinimumExperienceMonths=0,Location="Ahmedabad, Gujarat",WorkMode=WorkMode.Hybrid,SalaryMin=350000,SalaryMax=600000,ApplicationDeadline=DateTime.UtcNow.AddDays(45),RequiredSkills=[new(){Skill=s["C#"],MinimumProficiency=65,Weight=3},new(){Skill=s["ASP.NET Core"],MinimumProficiency=60,Weight=3},new(){Skill=s["REST API"],MinimumProficiency=55,Weight=2},new(){Skill=s["SQL Server"],MinimumProficiency=55,Weight=2},new(){Skill=s["Git"],MinimumProficiency=45}]});
  db.ProjectIdeas.AddRange(new ProjectIdea{Title="Placement Analytics API",Description="Build a role-secured API that reports placement readiness trends.",Difficulty=DifficultyLevel.Intermediate,RequiredSkillsCsv="C#,ASP.NET Core,REST API,SQL Server",ExpectedOutcomes="Authentication, API design, EF Core and reporting"},new ProjectIdea{Title="Containerized Job Board",Description="Create and deploy a job board using Docker.",Difficulty=DifficultyLevel.Advanced,RequiredSkillsCsv="ASP.NET Core,Docker,Git",ExpectedOutcomes="Deployment, CI workflow and container fundamentals"});
  db.Interviews.Add(new(){Title=".NET Developer Mock Interview",Category=InterviewCategory.Technical,TimeLimitMinutes=25,Questions=[new(){Text="Explain dependency injection and service lifetimes in ASP.NET Core.",EvaluationKeywords="dependency injection,transient,scoped,singleton",MaxScore=10},new(){Text="How would you secure a REST API?",EvaluationKeywords="authentication,authorization,HTTPS,validation",MaxScore=10}]});
  await db.SaveChangesAsync();
 }

 // ---------------------------------------------------------------------------
 // Master skill catalogue (idempotent by name). Returns number of rows added.
 // ---------------------------------------------------------------------------
 public static async Task<int> SeedSkillCatalogAsync(ApplicationDbContext db) {
  (string name,string cat)[] catalog=[
   ("C#","Technical"),("ASP.NET Core","Technical"),("REST API","Technical"),("SQL Server","Technical"),("Git","Tools"),("Docker","DevOps"),("JavaScript","Technical"),("Communication","Soft Skill"),("Problem Solving","Soft Skill"),("Teamwork","Soft Skill"),
   ("HTML/CSS","Technical"),("TypeScript","Technical"),("React","Technical"),("Angular","Technical"),("Vue.js","Technical"),("Node.js","Technical"),("Express.js","Technical"),("Python","Technical"),("Django","Technical"),("Flask","Technical"),
   ("Java","Technical"),("Spring Boot","Technical"),("Kotlin","Technical"),("Swift","Technical"),("Flutter","Technical"),("React Native","Technical"),("PHP","Technical"),("Laravel","Technical"),("WordPress","Technical"),("C++","Technical"),
   ("Go","Technical"),("GraphQL","Technical"),("Microservices","Technical"),("MongoDB","Database"),("MySQL","Database"),("PostgreSQL","Database"),("Azure","Cloud"),("AWS","Cloud"),("Kubernetes","DevOps"),("CI/CD","DevOps"),
   ("Linux","Technical"),("Selenium","Testing"),("Manual Testing","Testing"),("Automation Testing","Testing"),("Unit Testing","Testing"),("Pandas","Data"),("NumPy","Data"),("Machine Learning","Data"),("TensorFlow","Data"),("Data Analysis","Data"),
   ("Power BI","Data"),("Excel","Data"),("Networking","Technical"),("Cybersecurity","Technical"),("Ethical Hacking","Technical"),("Figma","Design"),("UI/UX Design","Design"),("Agile Methodology","Process"),("Project Management","Business"),("Business Analysis","Business"),
   ("Salesforce","Tools"),("SAP","Tools"),("Digital Marketing","Marketing"),("SEO","Marketing"),("Content Writing","Marketing")];
  var existing=await db.Skills.AsNoTracking().Select(x=>x.Name).ToListAsync();
  var set=new HashSet<string>(existing,StringComparer.OrdinalIgnoreCase);
  var added=0;
  foreach(var (name,cat) in catalog) if(set.Add(name)){db.Skills.Add(new Skill{Name=name,Category=cat});added++;}
  if(added>0) await db.SaveChangesAsync();
  return added;
 }

 // ---------------------------------------------------------------------------
 // Target job-role catalogue: 57 roles with realistic required-skill profiles.
 // Idempotent by role name. Returns number of roles added.
 // ---------------------------------------------------------------------------
 public static async Task<int> SeedJobRoleCatalogAsync(ApplicationDbContext db) {
  var skills=await db.Skills.ToDictionaryAsync(x=>x.Name,StringComparer.OrdinalIgnoreCase);
  var have=new HashSet<string>(await db.JobRoles.Select(x=>x.Name).ToListAsync(),StringComparer.OrdinalIgnoreCase);
  var added=0;
  foreach(var (name,desc,reqs) in RoleCatalog()) {
   if(!have.Add(name)) continue;
   db.JobRoles.Add(new JobRole{Name=name,Description=desc,RequiredSkills=reqs.Select(r=>new JobRoleSkill{Skill=skills[r.Skill],MinimumProficiency=r.Min,Weight=r.Weight}).ToList()});
   added++;
  }
  if(added>0) await db.SaveChangesAsync();
  return added;
 }

 // (Role name, short description, required skills: skill name, minimum proficiency %, weight)
 static (string Name,string Desc,(string Skill,int Min,int Weight)[] Reqs)[] RoleCatalog()=>[
  R(".NET Developer","Build secure, maintainable web applications and APIs with the Microsoft stack.",("C#",75,3),("ASP.NET Core",70,3),("REST API",65,2),("SQL Server",65,2),("Git",50,1),("Docker",40,1),("Communication",60,2)),
  R("ASP.NET MVC Developer","Deliver enterprise MVC web applications using ASP.NET Core.",("ASP.NET Core",70,3),("C#",70,3),("SQL Server",60,2),("HTML/CSS",55,2),("JavaScript",50,2),("Git",45,1)),
  R("Backend API Developer","Design and build scalable RESTful services and integrations.",("REST API",70,3),("SQL Server",65,2),("Microservices",55,2),("Docker",50,2),("Git",50,1),("Problem Solving",65,2)),
  R("Frontend Developer","Build responsive, accessible user interfaces for the web.",("HTML/CSS",70,3),("JavaScript",70,3),("React",60,3),("UI/UX Design",45,1),("Git",50,1),("Communication",55,1)),
  R("React Developer","Develop component-driven SPAs with the React ecosystem.",("React",75,3),("JavaScript",70,3),("TypeScript",60,2),("HTML/CSS",65,2),("REST API",55,2),("Git",50,1)),
  R("Angular Developer","Build structured enterprise frontends with Angular and TypeScript.",("Angular",70,3),("TypeScript",70,3),("HTML/CSS",65,2),("REST API",55,2),("Git",50,1)),
  R("Vue.js Developer","Create interactive interfaces using Vue.js and its ecosystem.",("Vue.js",70,3),("JavaScript",70,3),("HTML/CSS",65,2),("REST API",50,2),("Git",50,1)),
  R("Full Stack Developer","Work across frontend, backend and database layers of web products.",("JavaScript",65,2),("React",60,2),("Node.js",60,2),("REST API",65,3),("MongoDB",55,2),("HTML/CSS",60,2),("Git",55,1)),
  R("MERN Stack Developer","Build full-stack apps with MongoDB, Express, React and Node.",("React",70,3),("Node.js",65,3),("Express.js",65,3),("MongoDB",65,3),("JavaScript",70,3),("Git",50,1)),
  R("MEAN Stack Developer","Build full-stack apps with MongoDB, Express, Angular and Node.",("Angular",65,3),("Node.js",65,3),("Express.js",60,2),("MongoDB",65,3),("TypeScript",60,2),("Git",50,1)),
  R("Node.js Developer","Develop fast, event-driven backend services in JavaScript.",("Node.js",75,3),("Express.js",65,3),("JavaScript",70,3),("REST API",65,3),("MongoDB",55,2),("Docker",45,1)),
  R("Python Developer","Build applications, scripts and APIs in Python.",("Python",75,3),("REST API",60,2),("PostgreSQL",55,2),("Git",50,1),("Problem Solving",65,2)),
  R("Django Developer","Ship full-featured web apps with the Django framework.",("Django",70,3),("Python",75,3),("REST API",60,2),("PostgreSQL",55,2),("HTML/CSS",50,1)),
  R("Flask Developer","Build lightweight APIs and services with Flask.",("Flask",70,3),("Python",75,3),("REST API",65,2),("MySQL",50,2),("Docker",45,1)),
  R("Java Developer","Develop robust backend systems in Java.",("Java",75,3),("Spring Boot",60,2),("MySQL",55,2),("Git",50,1),("Problem Solving",65,2)),
  R("Spring Boot Developer","Build production-grade microservices with Spring Boot.",("Spring Boot",70,3),("Java",75,3),("REST API",65,3),("Microservices",55,2),("MySQL",55,2)),
  R("C++ Developer","Develop high-performance systems and applications in C++.",("C++",75,3),("Linux",55,2),("Problem Solving",70,3),("Git",50,1)),
  R("Go Developer","Build concurrent, cloud-native services in Go.",("Go",70,3),("REST API",65,3),("PostgreSQL",55,2),("Docker",55,2),("Kubernetes",45,1)),
  R("PHP Developer","Build and maintain dynamic websites in PHP.",("PHP",70,3),("MySQL",55,2),("HTML/CSS",55,2),("JavaScript",50,2),("Git",45,1)),
  R("Laravel Developer","Create elegant web applications with the Laravel framework.",("Laravel",70,3),("PHP",75,3),("MySQL",60,2),("REST API",55,2),("Git",50,1)),
  R("WordPress Developer","Customize and extend WordPress sites and themes.",("WordPress",70,3),("PHP",55,2),("HTML/CSS",60,2),("JavaScript",45,2),("SEO",40,1)),
  R("Android Developer (Kotlin)","Build native Android apps with Kotlin.",("Kotlin",70,3),("Java",55,2),("REST API",55,2),("Git",50,1),("Problem Solving",60,2)),
  R("iOS Developer (Swift)","Build native iOS apps with Swift.",("Swift",70,3),("REST API",55,2),("Git",50,1),("Problem Solving",60,2)),
  R("Flutter Developer","Ship cross-platform mobile apps from a single Dart codebase.",("Flutter",70,3),("REST API",55,2),("Git",50,1),("UI/UX Design",45,1)),
  R("React Native Developer","Build cross-platform mobile apps with React Native.",("React Native",70,3),("JavaScript",65,3),("REST API",55,2),("Git",50,1)),
  R("Mobile App Developer","Design and build apps for Android and iOS.",("Flutter",60,2),("React Native",60,2),("REST API",55,2),("Git",50,1),("UI/UX Design",45,1)),
  R("GraphQL API Developer","Design strongly-typed APIs with GraphQL.",("GraphQL",70,3),("Node.js",60,2),("TypeScript",55,2),("REST API",50,2),("MongoDB",50,1)),
  R("Database Administrator","Install, secure, tune and back up enterprise databases.",("SQL Server",75,3),("PostgreSQL",60,2),("Linux",55,2),("Azure",45,1),("Problem Solving",65,2)),
  R("SQL Developer","Write and optimize complex queries, procedures and reports.",("SQL Server",75,3),("MySQL",55,2),("Data Analysis",55,2),("Excel",50,1)),
  R("Data Analyst","Turn raw data into dashboards, insights and decisions.",("Data Analysis",70,3),("Excel",70,3),("Power BI",65,3),("SQL Server",60,2),("Python",50,2),("Communication",60,2)),
  R("Business Intelligence Analyst","Model data and deliver BI reporting across the organization.",("Power BI",70,3),("Data Analysis",65,3),("SQL Server",60,2),("Excel",65,3),("Communication",55,2)),
  R("Power BI Developer","Build semantic models and interactive Power BI reports.",("Power BI",75,3),("Data Analysis",65,3),("SQL Server",65,2),("Excel",60,2)),
  R("Data Scientist","Apply statistics and ML to solve business problems.",("Python",75,3),("Machine Learning",70,3),("Pandas",65,3),("NumPy",60,2),("Data Analysis",65,3),("Communication",55,1)),
  R("Machine Learning Engineer","Train, deploy and monitor ML models in production.",("Machine Learning",75,3),("Python",75,3),("TensorFlow",65,3),("NumPy",60,2),("Docker",45,1)),
  R("AI Engineer","Integrate AI/ML capabilities into products and workflows.",("Python",75,3),("Machine Learning",70,3),("TensorFlow",65,3),("REST API",55,2),("Azure",50,1)),
  R("Data Engineer","Build pipelines that move and transform data at scale.",("Python",70,3),("PostgreSQL",70,3),("Azure",60,2),("Data Analysis",60,2),("Docker",50,2)),
  R("DevOps Engineer","Automate build, release and infrastructure workflows.",("Docker",70,3),("Kubernetes",65,3),("CI/CD",70,3),("Linux",65,2),("Azure",55,2),("Git",60,2)),
  R("Cloud Engineer (Azure)","Design and operate workloads on Microsoft Azure.",("Azure",75,3),("Docker",60,2),("Networking",55,2),("Linux",55,2),("CI/CD",55,2)),
  R("Cloud Engineer (AWS)","Design and operate workloads on Amazon Web Services.",("AWS",75,3),("Docker",60,2),("Networking",55,2),("Linux",55,2),("CI/CD",55,2)),
  R("Site Reliability Engineer","Keep large-scale systems fast, reliable and observable.",("Linux",70,3),("Kubernetes",65,3),("Docker",65,3),("CI/CD",65,2),("Python",50,2)),
  R("QA Engineer (Manual)","Plan and execute manual test cases and report defects.",("Manual Testing",75,3),("Agile Methodology",50,2),("Communication",60,2),("Problem Solving",60,2),("SQL Server",40,1)),
  R("QA Automation Engineer","Automate regression and UI test suites.",("Automation Testing",70,3),("Selenium",70,3),("Python",50,2),("CI/CD",50,2),("Git",45,1)),
  R("SDET","Blend development and testing to build quality tooling.",("Automation Testing",70,3),("Selenium",65,3),("C#",55,2),("REST API",55,2),("Unit Testing",60,2)),
  R("Cybersecurity Analyst","Monitor, detect and respond to security threats.",("Cybersecurity",75,3),("Networking",70,3),("Linux",60,2),("Problem Solving",65,2)),
  R("Ethical Hacker / Penetration Tester","Find and exploit vulnerabilities before attackers do.",("Ethical Hacking",75,3),("Cybersecurity",70,3),("Networking",70,3),("Linux",65,3),("Python",50,2)),
  R("Network Engineer","Design, configure and troubleshoot enterprise networks.",("Networking",75,3),("Linux",60,2),("Cybersecurity",50,2),("Problem Solving",60,2)),
  R("System Administrator","Administer servers, users and core IT services.",("Linux",70,3),("Networking",65,2),("Docker",45,2),("Azure",45,1)),
  R("UI/UX Designer","Research and design intuitive product experiences.",("UI/UX Design",75,3),("Figma",75,3),("HTML/CSS",50,2),("Communication",60,2)),
  R("Product Designer","Own end-to-end product design from discovery to delivery.",("UI/UX Design",70,3),("Figma",70,3),("Communication",60,2),("HTML/CSS",45,1)),
  R("Business Analyst","Bridge business needs and technical solutions.",("Business Analysis",70,3),("Excel",55,2),("SQL Server",45,2),("Communication",70,3),("Agile Methodology",55,2)),
  R("Associate Project Manager","Plan, track and coordinate software projects.",("Project Management",65,3),("Communication",70,3),("Agile Methodology",60,2),("Excel",55,2),("Teamwork",65,2)),
  R("Scrum Master","Facilitate agile ceremonies and remove team blockers.",("Agile Methodology",75,3),("Project Management",65,3),("Communication",70,3),("Teamwork",65,2)),
  R("Digital Marketing Specialist","Run multi-channel digital campaigns and measure ROI.",("Digital Marketing",75,3),("SEO",70,3),("Content Writing",60,2),("Data Analysis",50,2),("Communication",65,2)),
  R("SEO Analyst","Grow organic traffic through technical and content SEO.",("SEO",75,3),("Digital Marketing",65,3),("Data Analysis",55,2),("Content Writing",55,2)),
  R("Technical Content Writer","Produce clear documentation, blogs and tutorials.",("Content Writing",75,3),("Communication",70,3),("SEO",50,2),("Digital Marketing",45,1)),
  R("Salesforce Developer","Build apps, automations and integrations on Salesforce.",("Salesforce",75,3),("REST API",55,2),("Data Analysis",50,2),("Communication",55,2)),
  R("SAP Associate Consultant","Support SAP implementations and business processes.",("SAP",75,3),("Business Analysis",55,2),("Excel",55,2),("Communication",60,2))];

 static (string,string,(string,int,int)[]) R(string n,string d,params (string,int,int)[] r)=>(n,d,r);

 // ---------------------------------------------------------------------------
 // Learning-resource catalogue (idempotent by topic) so every popular skill
 // has at least one roadmap-ready resource.
 // ---------------------------------------------------------------------------
 public static async Task<int> SeedLearningCatalogAsync(ApplicationDbContext db) {
  var skills=await db.Skills.ToDictionaryAsync(x=>x.Name,StringComparer.OrdinalIgnoreCase);
  var have=new HashSet<string>(await db.LearningResources.Select(x=>x.Topic).ToListAsync(),StringComparer.OrdinalIgnoreCase);
  (string skill,string topic,string desc,DifficultyLevel diff,int hours,string url)[] catalog=[
   L("ASP.NET Core","ASP.NET Core MVC Fundamentals","Controllers, model binding, validation, filters and Razor views.",DifficultyLevel.Intermediate,12,"https://learn.microsoft.com/aspnet/core/mvc/overview"),
   L("REST API","Design REST APIs","HTTP semantics, DTOs, status codes and API security.",DifficultyLevel.Intermediate,8,"https://learn.microsoft.com/aspnet/core/web-api/"),
   L("Docker","Docker for .NET","Containerize and configure an ASP.NET Core service.",DifficultyLevel.Beginner,6,"https://learn.microsoft.com/dotnet/core/docker/introduction"),
   L("Git","Git and GitHub Foundations","Branching, pull requests and collaborative workflows.",DifficultyLevel.Beginner,5,"https://skills.github.com/"),
   L("JavaScript","Modern JavaScript Essentials","Core language, DOM, async/await and modules.",DifficultyLevel.Beginner,10,"https://javascript.info/"),
   L("TypeScript","TypeScript Handbook","Types, interfaces and generics for safer JavaScript.",DifficultyLevel.Beginner,6,"https://www.typescriptlang.org/docs/handbook/intro.html"),
   L("HTML/CSS","Responsive Web Design with HTML & CSS","Layouts, Flexbox, Grid and responsive patterns.",DifficultyLevel.Beginner,10,"https://www.freecodecamp.org/learn/2022/responsive-web-design/"),
   L("React","React Fundamentals","Components, hooks, state and data fetching.",DifficultyLevel.Beginner,10,"https://react.dev/learn"),
   L("Angular","Angular Essentials","Components, services, routing and RxJS basics.",DifficultyLevel.Intermediate,12,"https://angular.dev/tutorials"),
   L("Node.js","Node.js and Express Fundamentals","Servers, middleware, routing and npm ecosystem.",DifficultyLevel.Beginner,10,"https://nodejs.org/en/learn"),
   L("Python","Python for Everybody","Variables, control flow, functions and data structures.",DifficultyLevel.Beginner,14,"https://www.py4e.com/"),
   L("Java","Java Programming I (MOOC.fi)","Object-oriented programming fundamentals in Java.",DifficultyLevel.Beginner,14,"https://java-programming.mooc.fi/"),
   L("Spring Boot","Building REST Services with Spring","Controllers, repositories and REST with Spring Boot.",DifficultyLevel.Intermediate,8,"https://spring.io/guides/gs/rest-service/"),
   L("SQL Server","Querying Data with Transact-SQL","SELECT, joins, aggregation and subqueries.",DifficultyLevel.Beginner,8,"https://learn.microsoft.com/training/paths/get-started-querying-with-transact-sql/"),
   L("MongoDB","MongoDB Getting Started","Documents, queries and aggregation pipeline.",DifficultyLevel.Beginner,6,"https://learn.mongodb.com/"),
   L("Power BI","Get Started with Power BI","Model data, build reports and publish dashboards.",DifficultyLevel.Beginner,10,"https://learn.microsoft.com/training/paths/get-started-power-bi/"),
   L("Data Analysis","Data Analysis Fundamentals","Descriptive statistics, cleaning and visualization basics.",DifficultyLevel.Beginner,8,"https://learn.microsoft.com/training/browse/?terms=data%20analysis"),
   L("Machine Learning","Machine Learning Foundations","Supervised learning, evaluation and Azure ML basics.",DifficultyLevel.Intermediate,15,"https://learn.microsoft.com/training/paths/get-started-with-artificial-intelligence-on-azure/"),
   L("Kubernetes","Kubernetes Basics","Pods, deployments, services and scaling.",DifficultyLevel.Intermediate,8,"https://kubernetes.io/docs/tutorials/kubernetes-basics/"),
   L("CI/CD","CI/CD with GitHub Actions","Automated build, test and deploy pipelines.",DifficultyLevel.Intermediate,6,"https://docs.github.com/actions/quickstart"),
   L("Linux","Linux Command Line for Beginners","Filesystem, permissions, processes and shell basics.",DifficultyLevel.Beginner,5,"https://ubuntu.com/tutorials/command-line-for-beginners"),
   L("Selenium","Selenium WebDriver Basics","Locators, waits and browser automation for tests.",DifficultyLevel.Intermediate,6,"https://www.selenium.dev/documentation/webdriver/"),
   L("Networking","Networking Fundamentals","TCP/IP, DNS, routing and common protocols.",DifficultyLevel.Beginner,8,"https://learn.microsoft.com/training/modules/network-fundamentals/"),
   L("Cybersecurity","Introduction to Cybersecurity","Threats, CIA triad, and basic defense practices.",DifficultyLevel.Beginner,6,"https://learn.microsoft.com/training/paths/describe-basic-concepts-of-cybersecurity/"),
   L("UI/UX Design","UX Design Foundations","User research, wireframing and usability principles.",DifficultyLevel.Beginner,8,"https://www.interaction-design.org/"),
   L("Figma","Figma for Beginners","Frames, components, auto-layout and prototyping.",DifficultyLevel.Beginner,4,"https://help.figma.com/hc/en-us/categories/360002051613"),
   L("Agile Methodology","Agile and Scrum Fundamentals","Sprints, backlog, ceremonies and the Scrum roles.",DifficultyLevel.Beginner,4,"https://scrumguides.org/"),
   L("Excel","Excel for Data Analysis","Formulas, pivot tables and charts for analysis.",DifficultyLevel.Beginner,5,"https://support.microsoft.com/excel")];
  var added=0;
  foreach(var (skill,topic,desc,diff,hours,url) in catalog) {
   if(!have.Add(topic)) continue;
   db.LearningResources.Add(new LearningResource{Skill=skills[skill],Topic=topic,Description=desc,Difficulty=diff,EstimatedHours=hours,ResourceUrl=url});
   added++;
  }
  if(added>0) await db.SaveChangesAsync();
  return added;
 }

 static (string,string,string,DifficultyLevel,int,string) L(string skill,string topic,string desc,DifficultyLevel d,int h,string u)=>(skill,topic,desc,d,h,u);

 static Question Q(string text,params (string text,bool correct)[] options)=>new(){Text=text,Difficulty=DifficultyLevel.Intermediate,Options=options.Select(o=>new QuestionOption{Text=o.text,IsCorrect=o.correct}).ToList()};
}
