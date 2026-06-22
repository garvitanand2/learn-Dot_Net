# dotnet-mvc-15days

A structured 15-day learning repository for **.NET 8 + ASP.NET MVC** — from zero to a deployed Task Manager app.

---

## What You Will Build

By Day 15 you will have a fully functional **Task Manager** web application featuring:
- MVC architecture (Models, Views, Controllers)
- Entity Framework Core with SQLite (full CRUD)
- ASP.NET Core Identity (register, login, logout)
- A REST API endpoint (`/api/tasks`)
- Shared Layout with responsive navigation

---

## Prerequisites

Install these before Day 1:

| Tool | Version | Download |
|------|---------|----------|
| .NET 8 SDK | 8.x | https://dotnet.microsoft.com/download/dotnet/8.0 |
| VS Code | Latest | https://code.visualstudio.com |
| C# Dev Kit (VS Code extension) | Latest | Search "C# Dev Kit" in VS Code Extensions |
| Git | Latest | https://git-scm.com |

> See [SETUP.md](SETUP.md) for step-by-step installation instructions.

---

## Curriculum

| Day | Topic | Folder |
|-----|-------|--------|
| 01 | C# Basics — variables, types, loops, null handling | [Day01_CSharp_Basics](Day01_CSharp_Basics/) |
| 02 | C# OOP — classes, inheritance, interfaces | [Day02_CSharp_OOP](Day02_CSharp_OOP/) |
| 03 | C# Advanced — LINQ, generics, collections | [Day03_CSharp_Advanced](Day03_CSharp_Advanced/) |
| 04 | MVC Introduction — pattern, request lifecycle, project structure | [Day04_MVC_Introduction](Day04_MVC_Introduction/) |
| 05 | Controllers & Routing — action methods, attribute routing | [Day05_Controllers_Routing](Day05_Controllers_Routing/) |
| 06 | Views & Razor — .cshtml, Tag Helpers, layouts | [Day06_Views_Razor](Day06_Views_Razor/) |
| 07 | Models & Data Annotations — validation, ViewModels | [Day07_Models_DataAnnotations](Day07_Models_DataAnnotations/) |
| 08 | EF Core Setup — DbContext, migrations, connection strings | [Day08_EFCore_Setup](Day08_EFCore_Setup/) |
| 09 | EF Core CRUD — async queries, Include(), related data | [Day09_EFCore_CRUD](Day09_EFCore_CRUD/) |
| 10 | Forms & Model Binding — POST, anti-forgery, TempData | [Day10_Forms_ModelBinding](Day10_Forms_ModelBinding/) |
| 11 | Authentication — ASP.NET Core Identity, [Authorize], roles | [Day11_Authentication](Day11_Authentication/) |
| 12 | Layouts, Partials & ViewComponents | [Day12_Layouts_Partials](Day12_Layouts_Partials/) |
| 13 | Web API — [ApiController], REST, Swagger, HttpClient | [Day13_WebAPI](Day13_WebAPI/) |
| 14 | Dependency Injection & Services — Repository pattern | [Day14_DependencyInjection](Day14_DependencyInjection/) |
| 15 | Capstone — Full Task Manager app | [Day15_Capstone](Day15_Capstone/) |

---

## How to Use This Repo (Daily Routine)

**Step 1 — Read `notes.md`** (~20 min)
Open the day's `notes.md`. Read through the theory, analogies, and annotated examples.

**Step 2 — Run the example** (~15 min)
```bash
cd DayXX_Topic/examples
dotnet new console -n DayXX --force   # Days 01–03 only
# Copy Program.cs content, then:
dotnet run
```
For Days 04–15, follow the project setup instructions in that day's notes.

**Step 3 — Do the exercises** (~30 min)
Open `exercises/exercise.md`. Attempt all 5 exercises. Check your answers against `exercises/solution/Solution.cs`.

**Step 4 — Read `real-world.md`** (~10 min)
Understand how today's concept connects to real production ASP.NET MVC code.

---

## Folder Structure per Day

```
DayXX_Topic/
├── notes.md                    ← Theory + annotated code
├── real-world.md               ← Production context
├── examples/
│   └── Program.cs              ← Runnable demo code
└── exercises/
    ├── exercise.md             ← 5 practice problems
    └── solution/
        └── Solution.cs         ← Complete solutions
```

---

## Cheat Sheet

All syntax from all 15 days in one place: [dotnet-mvc-cheatsheet.md](dotnet-mvc-cheatsheet.md)

---

## License

MIT — use freely for personal learning and teaching.
