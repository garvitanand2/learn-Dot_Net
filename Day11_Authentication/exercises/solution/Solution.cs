// Day 11 — Authentication Solutions (Code Reference)

Console.WriteLine("── Day 11 Solutions: Identity Code Reference ──\n");

Console.WriteLine(@"
// ── SOLUTION 1 — Identity Setup ──────────────────────────────────────────────

// Models/ApplicationUser.cs
public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FullName { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

// Data/AppDbContext.cs
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }
    protected override void OnModelCreating(ModelBuilder builder) { base.OnModelCreating(builder); }
}

// Program.cs additions
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.Password.RequireDigit      = true;
    options.Password.RequiredLength    = 8;
    options.Password.RequireUppercase  = false;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(opt => {
    opt.LoginPath = ""/Account/Login"";
    opt.ExpireTimeSpan = TimeSpan.FromDays(14);
});

// In pipeline (after app.UseRouting()):
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();  // required for Identity UI

// ── SOLUTION 2 — AccountController ───────────────────────────────────────────

[Route(""account"")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm)
    { _userManager = um; _signInManager = sm; }

    [HttpGet(""register"")]
    public IActionResult Register() => View();

    [HttpPost(""register""), ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new ApplicationUser { UserName = vm.Email, Email = vm.Email, FullName = vm.FullName };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (result.Succeeded) {
            await _userManager.AddToRoleAsync(user, ""User"");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction(""Index"", ""Home"");
        }
        foreach (var e in result.Errors) ModelState.AddModelError("""", e.Description);
        return View(vm);
    }

    [HttpGet(""login"")]
    public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost(""login""), ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(returnUrl ?? ""/tasks"");
        if (result.IsLockedOut) ModelState.AddModelError("""", ""Account locked. Try again later."");
        else ModelState.AddModelError("""", ""Invalid email or password."");
        return View(vm);
    }

    [HttpPost(""logout""), ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    { await _signInManager.SignOutAsync(); return RedirectToAction(""Index"", ""Home""); }
}

// ── SOLUTION 3 — Scoped Tasks ─────────────────────────────────────────────────

// Add UserId to TaskItem:
public string? UserId { get; set; }
public ApplicationUser? User { get; set; }  // navigation property

// In TasksController:
[Authorize]
[Route(""tasks"")]
public class TasksController : Controller
{
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("""")]
    public async Task<IActionResult> Index()
    {
        var tasks = await _db.Tasks
            .Where(t => t.UserId == GetUserId())
            .Include(t => t.Category)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tasks);
    }

    [HttpPost(""{id:int}/delete""), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null || task.UserId != GetUserId()) return NotFound();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

// ── SOLUTION 4 — Seed Admin Role & User ──────────────────────────────────────

// In Program.cs (after app.Build()):
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    if (!await roleManager.RoleExistsAsync(""Admin""))
        await roleManager.CreateAsync(new IdentityRole(""Admin""));
    if (!await roleManager.RoleExistsAsync(""User""))
        await roleManager.CreateAsync(new IdentityRole(""User""));

    var adminEmail = ""admin@taskmanager.com"";
    if (await userManager.FindByEmailAsync(adminEmail) == null) {
        var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = ""Admin"" };
        await userManager.CreateAsync(admin, ""Admin@123"");
        await userManager.AddToRoleAsync(admin, ""Admin"");
    }
}

// AdminController
[Authorize(Roles = ""Admin"")]
public class AdminController : Controller
{
    public async Task<IActionResult> Index()
    {
        var allTasks = await _db.Tasks.Include(t => t.User).Include(t => t.Category).ToListAsync();
        return View(allTasks);
    }
}
");

Console.WriteLine("\n✓ All Day 11 exercises complete!");
Console.WriteLine("Run: dotnet ef migrations add AddIdentity && dotnet ef database update");
