// Day 15 — Capstone: Complete Task Manager Reference Implementation
// This file contains the complete source for all key files in the Task Manager application.

Console.WriteLine("── Day 15 Complete Task Manager Reference ──\n");
Console.WriteLine("This file contains the full source code organized by file.");
Console.WriteLine("Copy each section to the corresponding file in your project.\n");

Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║                   COMPLETE FILE REFERENCE                     ║
╚══════════════════════════════════════════════════════════════╝

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Program.cs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Repositories;
using TaskManager.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString(""DefaultConnection"")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit           = true;
    options.Password.RequiredLength         = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase       = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(15);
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

// Swagger (optional)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler(""/Home/Error"");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();   // ← must come before UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: ""default"",
    pattern: ""{controller=Dashboard}/{action=Index}/{id?}"");

app.Run();

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: appsettings.json  (add this ConnectionStrings section)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
{
  ""ConnectionStrings"": {
    ""DefaultConnection"": ""Data Source=tasks.db""
  },
  ""Logging"": {
    ""LogLevel"": { ""Default"": ""Information"", ""Microsoft.AspNetCore"": ""Warning"" }
  },
  ""AllowedHosts"": ""*""
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Controllers/AccountController.cs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[Route(""account"")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm)
    {
        _userManager = um;
        _signInManager = sm;
    }

    [HttpGet(""register"")]
    public IActionResult Register() => View();

    [HttpPost(""register"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new ApplicationUser { UserName = vm.Email, Email = vm.Email, DisplayName = vm.DisplayName };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction(""Index"", ""Dashboard"");
        }
        foreach (var err in result.Errors)
            ModelState.AddModelError(string.Empty, err.Description);
        return View(vm);
    }

    [HttpGet(""login"")]
    public IActionResult Login(string? returnUrl = null) { ViewData[""ReturnUrl""] = returnUrl; return View(); }

    [HttpPost(""login"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? Url.Action(""Index"", ""Dashboard"")!);
        if (result.IsLockedOut)
            return RedirectToAction(""Lockout"");
        ModelState.AddModelError(string.Empty, ""Invalid login attempt."");
        return View(vm);
    }

    [HttpPost(""logout"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(""Login"");
    }

    [HttpGet(""lockout"")]
    public IActionResult Lockout() => View();
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Controllers/TasksController.cs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[Authorize]
[Route(""tasks"")]
public class TasksController : Controller
{
    private readonly ITaskService _taskService;
    private readonly ICategoryService _categoryService;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public TasksController(ITaskService ts, ICategoryService cs) { _taskService = ts; _categoryService = cs; }

    [HttpGet("""")] public async Task<IActionResult> Index(string? status = null, int page = 1)
    {
        var tasks = await _taskService.GetAllAsync(GetUserId(), status, page);
        ViewBag.Status = status;
        return View(tasks);
    }

    [HttpGet(""create"")]
    public async Task<IActionResult> Create()
    {
        var vm = new CreateTaskViewModel { Categories = await _categoryService.GetSelectListAsync(GetUserId()) };
        return View(vm);
    }

    [HttpPost("""")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTaskViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await _categoryService.GetSelectListAsync(GetUserId());
            return View(vm);
        }
        await _taskService.CreateAsync(vm, GetUserId());
        TempData[""Success""] = ""Task created successfully!"";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet(""{id:int}/edit"")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _taskService.GetByIdAsync(id, GetUserId());
        if (task is null) return NotFound();
        var vm = new EditTaskViewModel {
            Title = task.Title, Description = task.Description,
            Priority = task.Priority, DueDate = task.DueDate,
            IsCompleted = task.IsCompleted, CategoryId = task.CategoryId,
            Categories = await _categoryService.GetSelectListAsync(GetUserId())
        };
        return View(vm);
    }

    [HttpPost(""{id:int}/edit"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTaskViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await _categoryService.GetSelectListAsync(GetUserId());
            return View(vm);
        }
        await _taskService.UpdateAsync(id, vm, GetUserId());
        TempData[""Success""] = ""Task updated!"";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""{id:int}/toggle"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _taskService.ToggleCompleteAsync(id, GetUserId());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""{id:int}/delete"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskService.DeleteAsync(id, GetUserId());
        TempData[""Success""] = ""Task deleted."";
        return RedirectToAction(nameof(Index));
    }
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Controllers/DashboardController.cs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[Authorize]
public class DashboardController : Controller
{
    private readonly ITaskService _taskService;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public DashboardController(ITaskService ts) => _taskService = ts;

    public async Task<IActionResult> Index()
    {
        var stats  = await _taskService.GetStatsAsync(GetUserId());
        var recent = await _taskService.GetRecentAsync(GetUserId(), 5);
        var vm = new DashboardViewModel {
            TotalTasks     = stats.Total,
            CompletedTasks = stats.Completed,
            PendingTasks   = stats.Pending,
            OverdueTasks   = stats.Overdue,
            RecentTasks    = recent
        };
        return View(vm);
    }
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Controllers/Api/TasksApiController.cs
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[ApiController]
[Authorize]
[Route(""api/tasks"")]
public class TasksApiController : ControllerBase
{
    private readonly ITaskService _taskService;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public TasksApiController(ITaskService ts) => _taskService = ts;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskApiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskApiDto>>> GetAll([FromQuery] string? status = null)
    {
        var tasks = await _taskService.GetAllAsync(GetUserId(), status);
        return Ok(tasks.Select(t => new TaskApiDto(t.Id, t.Title, t.IsCompleted,
            t.Priority, GetPriorityLabel(t.Priority), t.DueDate,
            t.Category?.Name, t.CreatedAt)));
    }

    [HttpGet(""{id:int}"")]
    public async Task<ActionResult<TaskApiDto>> GetById(int id)
    {
        var t = await _taskService.GetByIdAsync(id, GetUserId());
        if (t is null) return NotFound(new { message = $""Task {id} not found"" });
        return Ok(new TaskApiDto(t.Id, t.Title, t.IsCompleted, t.Priority,
            GetPriorityLabel(t.Priority), t.DueDate, t.Category?.Name, t.CreatedAt));
    }

    [HttpGet(""stats"")]
    public async Task<IActionResult> GetStats()
    {
        var s = await _taskService.GetStatsAsync(GetUserId());
        return Ok(new { s.Total, s.Completed, s.Pending, s.Overdue,
            completionRate = s.Total > 0 ? Math.Round(s.Completed * 100.0 / s.Total, 1) : 0 });
    }

    private static string GetPriorityLabel(int p) => p switch {
        1 => ""Very Low"", 2 => ""Low"", 3 => ""Medium"", 4 => ""High"", 5 => ""Critical"", _ => ""Unknown""
    };
}

public record TaskApiDto(int Id, string Title, bool IsCompleted, int Priority,
    string PriorityLabel, DateTime? DueDate, string? Category, DateTime CreatedAt);

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Views/Shared/_Layout.cshtml
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='utf-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0' />
    <title>@ViewData[""Title""] — Task Manager</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
    @await RenderSectionAsync(""Styles"", required: false)
</head>
<body>
    <nav class='navbar navbar-expand-lg navbar-dark bg-primary'>
        <div class='container'>
            <a class='navbar-brand' asp-controller='Dashboard' asp-action='Index'>TaskManager</a>
            <div class='navbar-nav ms-auto'>
                @if (User.Identity?.IsAuthenticated == true)
                {
                    <a class='nav-link' asp-controller='Tasks' asp-action='Index'>My Tasks</a>
                    <span class='nav-link text-light'>@User.Identity.Name</span>
                    <form asp-controller='Account' asp-action='Logout' method='post' class='d-inline'>
                        @Html.AntiForgeryToken()
                        <button type='submit' class='btn btn-outline-light btn-sm ms-2'>Logout</button>
                    </form>
                }
                else
                {
                    <a class='nav-link' asp-controller='Account' asp-action='Login'>Login</a>
                    <a class='nav-link' asp-controller='Account' asp-action='Register'>Register</a>
                }
            </div>
        </div>
    </nav>
    <main class='container mt-4'>
        @RenderBody()
    </main>
    <script src='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js'></script>
    @await RenderSectionAsync(""Scripts"", required: false)
</body>
</html>

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
FILE: Views/Account/Register.cshtml
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
@model RegisterViewModel
@{ ViewData[""Title""] = ""Register""; }
<div class='row justify-content-center'>
  <div class='col-md-5'>
    <h2 class='mb-4'>Create Account</h2>
    <form asp-action='Register' method='post'>
      <div asp-validation-summary='ModelOnly' class='alert alert-danger'></div>
      <div class='mb-3'>
        <label asp-for='DisplayName' class='form-label'></label>
        <input asp-for='DisplayName' class='form-control' />
        <span asp-validation-for='DisplayName' class='text-danger small'></span>
      </div>
      <div class='mb-3'>
        <label asp-for='Email' class='form-label'></label>
        <input asp-for='Email' class='form-control' />
        <span asp-validation-for='Email' class='text-danger small'></span>
      </div>
      <div class='mb-3'>
        <label asp-for='Password' class='form-label'></label>
        <input asp-for='Password' class='form-control' />
        <span asp-validation-for='Password' class='text-danger small'></span>
      </div>
      <div class='mb-3'>
        <label asp-for='ConfirmPassword' class='form-label'></label>
        <input asp-for='ConfirmPassword' class='form-control' />
        <span asp-validation-for='ConfirmPassword' class='text-danger small'></span>
      </div>
      <button type='submit' class='btn btn-primary w-100'>Create Account</button>
    </form>
    <p class='mt-3 text-center'>Already have an account? <a asp-action='Login'>Sign in</a></p>
  </div>
</div>
");

Console.WriteLine("\n✓ Day 15 Complete — You've built a full .NET 8 MVC Task Manager!");
Console.WriteLine("\nNext steps after Day 15:");
Console.WriteLine("  • Deploy to Azure App Service (free tier)");
Console.WriteLine("  • Add email confirmation via SendGrid");
Console.WriteLine("  • Add file attachments to tasks (Azure Blob Storage)");
Console.WriteLine("  • Add real-time updates with SignalR");
Console.WriteLine("  • Write integration tests with WebApplicationFactory<Program>");
Console.WriteLine("  • Add React/Vue frontend consuming the /api/tasks endpoint");
