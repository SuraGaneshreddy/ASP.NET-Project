<<<<<<< HEAD
# SkillBridge — Smart Skill Gap & Job Readiness Platform

A production-oriented college-project baseline built with **ASP.NET Core MVC 8**, C#, EF Core 8, SQL Server, ASP.NET Core Identity, Bootstrap 5, JavaScript and Chart.js.

## Architecture

The solution uses a pragmatic layered MVC structure. Controllers own HTTP concerns and authorization; services own calculations and extensibility; EF Core owns persistence; view models isolate forms and dashboard projections.

```text
SkillBridge/
├── SkillBridge.sln
├── Dockerfile / docker-compose.yml
├── SkillBridge.Web/
│   ├── Controllers/       MVC and protected REST endpoints
│   ├── Data/              DbContext and idempotent seed bootstrapper
│   ├── DTOs/              Reserved for external API contracts
│   ├── Helpers/           Reserved for cross-cutting helpers
│   ├── Migrations/        Complete SQL Server InitialCreate migration + snapshot
│   ├── Models/            Normalized domain and Identity user
│   ├── Services/          Gap, readiness, match, roadmap, storage, parser/evaluator ports
│   ├── ViewModels/        Validated input and read projections
│   ├── Views/             Responsive role-specific Razor UI
│   ├── wwwroot/           Bootstrap, JS and custom dashboard CSS
│   ├── Program.cs
│   └── appsettings.json
└── SkillBridge.Tests/     xUnit service tests with EF InMemory
```

### Service boundaries

- `ISkillGapService`: weighted role requirement comparison and Critical/High/Medium/Low classification.
- `IReadinessService`: transparent weighted score plus an explanation for each contribution. It explicitly states the score is not an employment probability.
- `IJobMatchingService`: weighted, capped requirement fit; returns matching/missing skills and preparation guidance.
- `IRoadmapService`: generates prioritized resources from target-role gaps.
- `IInterviewEvaluator`: replaceable rule-based evaluator; future AI implementation can be injected.
- `IResumeParser`: no-AI implementation returns null; future NLP service can replace it without changing upload/controller logic.
- `IFileStorage`: local non-web-root implementation; replace with Azure Blob/S3 for production.

## ER diagram

```mermaid
erDiagram
  ApplicationUser ||--o| Student : owns
  ApplicationUser ||--o{ Company : manages
  ApplicationUser ||--o{ Notification : receives
  Student ||--o{ Education : has
  Student ||--o{ Certification : earns
  Student ||--o{ Internship : completes
  Student ||--o{ StudentProject : builds
  Student ||--o{ StudentSkill : possesses
  Skill ||--o{ StudentSkill : measured_as
  Student }o--o| JobRole : targets
  JobRole ||--o{ JobRoleSkill : requires
  Skill ||--o{ JobRoleSkill : required
  Skill ||--o{ Assessment : tested_by
  Assessment ||--o{ Question : contains
  Question ||--o{ QuestionOption : offers
  Student ||--o{ AssessmentResult : attempts
  Assessment ||--o{ AssessmentResult : produces
  AssessmentResult ||--o{ StudentAnswer : records
  Company ||--o{ Job : posts
  Job ||--o{ JobSkill : requires
  Skill ||--o{ JobSkill : required
  Student ||--o{ StudentJobMatch : receives
  Job ||--o{ StudentJobMatch : calculated_for
  Skill ||--o{ LearningResource : teaches
  Student ||--o{ LearningRoadmap : follows
  JobRole ||--o{ LearningRoadmap : guides
  LearningRoadmap ||--o{ LearningRoadmapItem : contains
  LearningResource ||--o{ LearningRoadmapItem : assigned
  Student ||--o{ Resume : uploads
  Interview ||--o{ InterviewQuestion : contains
  Student ||--o{ InterviewResult : completes
  Interview ||--o{ InterviewResult : produces
  InterviewResult ||--o{ InterviewAnswer : records
  Student ||--o{ ReadinessSnapshot : tracks
```

Composite keys prevent duplicate StudentSkill, JobRoleSkill and JobSkill rows. Unique indexes prevent duplicate student accounts and duplicate persisted student/job matches. Decimal score columns use explicit precision. Destructive relationships are restricted or set null where preserving historical data matters.

## Implemented demo flow

1. Student registration creates an Identity account and Student profile.
2. Profile, target role, education, skills, certifications, internships and projects can be managed.
3. Timed MCQ assessment is automatically scored; verified skill proficiency is updated.
4. Gap engine compares proficiency to weighted target-role thresholds.
5. Readiness is recalculated and snapshotted with factor-by-factor explanations.
6. A prioritized learning roadmap is generated and progress can be updated.
7. Jobs can be searched/filtered and show transparent match/missing-skill data.
8. Resume uploads enforce size, extension and MIME allowlists and are stored outside `wwwroot`.
9. Mock interview answers receive configurable rule-based scores and feedback.
10. Recruiters create companies/jobs, inspect authorized candidate matches and shortlist.
11. College administrators see readiness, demand, skill-gap and assessment analytics.

## Authentication and authorization

Roles are `Student`, `CollegeAdmin`, `Recruiter`, and `SuperAdmin`. Identity provides password hashing, lockout and secure cookies. Controllers and APIs apply role authorization. Mutating MVC actions validate anti-forgery tokens globally. Queries scope student resources to the logged-in Student ID and recruiter resources to the owning company. APIs return calculated projections rather than sensitive Identity/file records.

Seeded local demo users (all use `Demo@12345`):

| Role | Email |
|---|---|
| Student | `student@skillbridge.local` |
| Recruiter | `recruiter@skillbridge.local` |
| College Admin | `admin@skillbridge.local` |
| Super Admin | `superadmin@skillbridge.local` |

Change/remove demo credentials outside development.

## Master catalog (seeded automatically)

The seeder inserts master reference data idempotently (safe to run against an existing database — nothing is duplicated):

- **65 skills** across Technical, Database, Cloud, DevOps, Testing, Data, Design, Business and Marketing categories
- **57 target job roles** (backend, frontend, mobile, data/AI, cloud/DevOps, QA, security, design, business) each with realistic required skills, minimum proficiency percentages and weights — these drive skill-gap analysis, readiness scoring and roadmap generation
- **28 curated learning resources** mapped to popular skills so generated roadmaps are actionable

Demo accounts, the demo student/company/job/assessment are only seeded when `SeedDemoData=true`.

## Local setup (SQL Server)

Prerequisites: .NET 8 SDK and SQL Server 2019+ / SQL Server Express / LocalDB on Windows.

```bash
git clone <repository-url>
cd SkillBridge
dotnet restore
dotnet tool restore
dotnet ef database update --project SkillBridge.Web --startup-project SkillBridge.Web
dotnet run --project SkillBridge.Web
```

The application also runs migrations and idempotent seed setup at startup. Edit `ConnectionStrings:DefaultConnection`, or preferably provide it through user secrets:

```bash
cd SkillBridge.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=SkillBridge;..."
```

## Tests

```bash
dotnet test SkillBridge.sln
```

Tests cover gap classification, weighted/readable readiness scoring, capped job matching and rule-based interview evaluation.

## Docker deployment

```bash
docker compose up --build
# open http://localhost:8080
```

Before non-local deployment:

1. Replace the sample SA password and provide secrets through the hosting secret store; never commit production credentials.
2. Use managed SQL Server/Azure SQL, TLS, backups and least-privilege database credentials.
3. Persist ASP.NET Core Data Protection keys across replicas.
4. Replace `LocalFileStorage` with private object storage, malware scanning and short-lived download links.
5. Set `ASPNETCORE_ENVIRONMENT=Production`, configure reverse-proxy HTTPS, health checks, centralized structured logs and alerting.
6. Remove or rotate seeded users and review retention/privacy policy for student data.
7. Run migrations as a controlled release step for multi-instance deployments rather than from every replica.

Example release build:

```bash
dotnet publish SkillBridge.Web/SkillBridge.Web.csproj -c Release -o publish
```

## Extending AI/ML safely

Implement the existing interfaces in a separate service adapter and register it in `Program.cs`. Do not send resumes, answers or profiles to a third party without consent, minimization and an appropriate retention agreement. Keep deterministic scoring available as an explanation/fallback. Additional future ports can follow the same pattern for job-description extraction, skill recommendation and placement-readiness prediction.
=======
# ASP.NET-Project
>>>>>>> e0a7e9a63304b9f5ce2719f90f71a6d5046c74c0
