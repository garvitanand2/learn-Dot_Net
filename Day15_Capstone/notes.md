# Day 15 — Capstone: Task Manager Web App

**Time estimate:** 90–120 minutes  
**Daily goal:** Build the complete Task Manager application from scratch using everything from Days 1–14. By the end you have a deployable, authenticated, database-backed MVC web app with a REST API endpoint.

---

## What You're Building

A **Task Manager** web application with:
- User registration and login (ASP.NET Core Identity)
- Full CRUD for tasks (Create, Read, Update, Delete)
- Category system with filtering
- Priority levels (1–5), due dates, completion tracking
- Dashboard with stats
- REST API endpoint (`GET /api/tasks`) returning JSON
- Responsive Bootstrap UI with Layout, Partials, and ViewComponents
- Clean service layer with Dependency Injection

---

## Project Structure

```
TaskManager/
├── Controllers/
│   ├── AccountController.cs      ← Day 11: Register, Login, Logout
│   ├── DashboardController.cs    ← Day 05: Index with stats
│   ├── TasksController.cs        ← Days 05,09,10: Full CRUD
│   ├── CategoriesController.cs   ← Day 09: Category CRUD
│   └── Api/
│       └── TasksApiController.cs ← Day 13: REST endpoint
├── Models/
│   ├── TaskItem.cs               ← Day 07: Entity + annotations
│   ├── Category.cs               ← Day 07: Entity
│   └── ApplicationUser.cs        ← Day 11: Extended IdentityUser
├── ViewModels/
│   ├── Tasks/
│   │   ├── CreateTaskViewModel.cs
│   │   ├── EditTaskViewModel.cs
│   │   └── TaskIndexViewModel.cs
│   ├── Account/
│   │   ├── RegisterViewModel.cs
│   │   └── LoginViewModel.cs
│   └── DashboardViewModel.cs
├── Services/
│   ├── ITaskService.cs           ← Day 14: Interface
│   ├── TaskService.cs            ← Day 14: Implementation
│   ├── ICategoryService.cs
│   └── CategoryService.cs
├── Repositories/
│   ├── IRepository.cs            ← Day 14: Generic interface
│   ├── EfRepository.cs
│   ├── ITaskRepository.cs
│   └── TaskRepository.cs
├── Data/
│   └── AppDbContext.cs           ← Day 08: DbContext
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml        ← Day 12: Root layout
│   │   ├── _ValidationSummary.cshtml  ← Day 12: Partial
│   │   └── Components/
│   │       └── TaskStats/
│   │           └── Default.cshtml ← Day 12: ViewComponent view
│   ├── Tasks/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Edit.cshtml
│   ├── Dashboard/
│   │   └── Index.cshtml
│   └── Account/
│       ├── Register.cshtml
│       └── Login.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json              ← Day 08: Connection string
└── Program.cs                   ← Days 04,08,11,14: Full pipeline
```

---

## Step-by-Step Build

### Step 1 — Create the Project

```bash
dotnet new mvc -n TaskManager --auth Individual
cd TaskManager
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
```

> `--auth Individual` scaffolds Identity automatically. You can also start from a clean `dotnet new mvc` and add Identity manually (as covered in Day 11).

---

### Step 2 — Domain Models

```csharp
// Models/Category.cs
public class Category
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    [StringLength(7, MinimumLength = 7)] // hex color "#FF5733"
    public string Color { get; set; } = "#6c757d";

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

// Models/TaskItem.cs
public class TaskItem
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

// Models/ApplicationUser.cs
public class ApplicationUser : IdentityUser
{
    [StringLength(50)]
    public string? DisplayName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

---

### Step 3 — DbContext

```csharp
// Data/AppDbContext.cs
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Global query filter — soft delete
        builder.Entity<TaskItem>().HasQueryFilter(t => !t.IsDeleted);

        builder.Entity<TaskItem>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Category>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed default categories
        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work",     Color = "#0d6efd", UserId = "" },
            new Category { Id = 2, Name = "Personal", Color = "#198754", UserId = "" },
            new Category { Id = 3, Name = "Shopping", Color = "#ffc107", UserId = "" }
        );
    }
}
```

---

### Step 4 — Program.cs (Full Pipeline)

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit           = true;
    options.Password.RequiredLength         = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.User.RequireUniqueEmail         = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Services
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// API + Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ORDER MATTERS: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
```

---

### Step 5 — ViewModels

```csharp
// ViewModels/Tasks/CreateTaskViewModel.cs
public class CreateTaskViewModel
{
    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }

    // Populated in controller, not bound from form
    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}

// ViewModels/DashboardViewModel.cs
public class DashboardViewModel
{
    public int TotalTasks     { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks   { get; set; }
    public int OverdueTasks   { get; set; }
    public double CompletionRate => TotalTasks > 0
        ? Math.Round(CompletedTasks * 100.0 / TotalTasks, 1)
        : 0;
    public IEnumerable<TaskItem> RecentTasks { get; set; } = new List<TaskItem>();
}
```

---

### Step 6 — Run Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### Step 7 — Key Views

**Views/Tasks/Index.cshtml:**
```html
@model TaskIndexViewModel
@{
    ViewData["Title"] = "My Tasks";
}

<div class="d-flex justify-content-between align-items-center mb-3">
    <h2>My Tasks</h2>
    <a asp-action="Create" class="btn btn-primary">+ New Task</a>
</div>

@if (TempData["Success"] != null)
{
    <div class="alert alert-success alert-dismissible fade show">
        @TempData["Success"]
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}

<div class="row">
@foreach (var task in Model.Tasks)
{
    <div class="col-md-6 mb-3">
        <div class="card @(task.IsCompleted ? "border-success" : task.DueDate < DateTime.Today ? "border-danger" : "")">
            <div class="card-body">
                <h5 class="card-title @(task.IsCompleted ? "text-decoration-line-through text-muted" : "")">
                    @task.Title
                </h5>
                <p class="card-text text-muted small">
                    Priority: @task.Priority/5
                    @if (task.DueDate.HasValue)
                    {
                        <span>| Due: @task.DueDate.Value.ToString("MMM dd")</span>
                    }
                    @if (task.Category != null)
                    {
                        <span class="badge ms-1" style="background:@task.Category.Color">@task.Category.Name</span>
                    }
                </p>
                <div class="d-flex gap-2">
                    <a asp-action="Edit" asp-route-id="@task.Id" class="btn btn-sm btn-outline-secondary">Edit</a>
                    <form asp-action="Delete" asp-route-id="@task.Id" method="post" class="d-inline">
                        @Html.AntiForgeryToken()
                        <button type="submit" class="btn btn-sm btn-outline-danger"
                                onclick="return confirm('Delete this task?')">Delete</button>
                    </form>
                </div>
            </div>
        </div>
    </div>
}
</div>
```

---

## Final Checklist

Before calling the project complete, verify each item:

### Functionality
- [ ] Users can register with email and password (validation enforced)
- [ ] Users can log in and see only their own tasks
- [ ] Create task with title, priority, optional due date and category
- [ ] Edit existing task (form pre-populated with current values)
- [ ] Mark task complete/incomplete
- [ ] Delete task (with confirmation)
- [ ] Dashboard shows counts: total, completed, pending, overdue
- [ ] `GET /api/tasks` returns JSON array of the current user's tasks
- [ ] Swagger UI accessible at `/swagger` in Development

### Security
- [ ] `[Authorize]` on `TasksController` (logged-out users redirect to login)
- [ ] All POST/PUT/DELETE actions have `[ValidateAntiForgeryToken]`
- [ ] Tasks are scoped to `UserId` (user A cannot see user B's tasks)
- [ ] `[Bind]` or ViewModels prevent mass assignment

### Code Quality
- [ ] Controllers have no direct `AppDbContext` references
- [ ] All DB operations are `async`/`await`
- [ ] EF Core queries use `Include()` for related data (no N+1)
- [ ] Migrations applied, database exists

### UI
- [ ] `_Layout.cshtml` has navigation with Login/Logout links
- [ ] Form validation errors displayed inline
- [ ] Success messages via `TempData`
- [ ] Works on mobile (Bootstrap responsive grid)

---

## Key Takeaways — 15-Day Summary

| Day | Concept | How it shows up in the app |
|-----|---------|---------------------------|
| 01 | C# Types & Strings | `TaskItem` properties, model validation |
| 02 | OOP & Interfaces | `ITaskService`, `ITaskRepository`, `ApplicationUser : IdentityUser` |
| 03 | Collections & LINQ | Task filtering, stats aggregation, category dropdown |
| 04 | MVC Pattern | Entire app structure: Controllers, Views, Models |
| 05 | Controllers & Routing | `[Route("tasks")]`, `[HttpGet("{id:int}/edit")]` |
| 06 | Razor & Tag Helpers | All `.cshtml` views, `asp-for`, `asp-action` |
| 07 | Data Annotations | `[Required]`, `[Range]`, `[StringLength]`, ViewModels |
| 08 | EF Core Setup | `AppDbContext`, migrations, connection string |
| 09 | EF Core CRUD | `ToListAsync`, `FindAsync`, `SaveChangesAsync`, `Include` |
| 10 | Forms & Binding | Create/Edit forms, anti-forgery tokens, `[Bind]` |
| 11 | Authentication | Register, Login, Logout, `[Authorize]`, user scoping |
| 12 | Layouts & Partials | `_Layout.cshtml`, `_ValidationSummary`, `TaskStats` ViewComponent |
| 13 | Web API | `TasksApiController`, DTOs, Swagger |
| 14 | Dependency Injection | `ITaskService`, `ITaskRepository`, service lifetimes |
| 15 | Capstone | Everything assembled into production-ready app |

Congratulations — you built a full-stack .NET 8 MVC web application!
