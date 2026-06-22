# Day 11 — Authentication & Authorization

**Time estimate:** 75–90 minutes  
**Daily goal:** Add user registration, login, and logout to your app using ASP.NET Core Identity. Protect pages with `[Authorize]`.

---

## Authentication vs Authorization

| | Authentication | Authorization |
|--|---|---|
| **Question** | Who are you? | What can you do? |
| **Answer** | You are Alice (confirmed by password) | Alice can view tasks, but not delete others' tasks |
| **ASP.NET Core** | `UseAuthentication` + Identity | `UseAuthorization` + `[Authorize]` |

---

## 1. Install ASP.NET Core Identity

```bash
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Identity.UI  # built-in Register/Login pages
```

---

## 2. Extend IdentityUser (Optional but Recommended)

```csharp
// Models/ApplicationUser.cs
public class ApplicationUser : IdentityUser
{
    // IdentityUser already has: Id, Email, UserName, PasswordHash, PhoneNumber, etc.
    // Add your custom fields:
    [StringLength(100)]
    public string? FullName { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public string? AvatarUrl { get; set; }

    // Navigation — tasks created by this user
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
```

---

## 3. Update AppDbContext

```csharp
// Extend IdentityDbContext<ApplicationUser> instead of DbContext
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);  // call base to set up Identity tables
        // Your seed data etc.
    }
}
```

---

## 4. Register Identity in Program.cs

```csharp
// Add Identity services
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Password requirements
    options.Password.RequireDigit           = true;
    options.Password.RequireLowercase       = true;
    options.Password.RequireUppercase       = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength         = 8;

    // Account confirmation
    options.SignIn.RequireConfirmedAccount  = false; // true for email verification

    // Lockout
    options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

// Configure cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath       = "/Account/Login";
    options.LogoutPath      = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan  = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;  // reset expiry on activity
});
```

---

## 5. Add Middleware (Order Matters!)

```csharp
// In Program.cs — MUST be in this order
app.UseRouting();
app.UseAuthentication();   // read cookie, set User principal
app.UseAuthorization();    // enforce [Authorize] attributes
app.MapControllerRoute(...);
app.MapRazorPages();       // required for Identity UI pages (/Identity/Account/Login)
```

---

## 6. Run Migration for Identity Tables

```bash
dotnet ef migrations add AddIdentity
dotnet ef database update
```

This adds 5 tables: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserTokens`.

---

## 7. Custom Account Controller

```csharp
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET /Account/Register
    [HttpGet]
    public IActionResult Register() => View();

    // POST /Account/Register
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            UserName    = vm.Email,
            Email       = vm.Email,
            FullName    = vm.FullName
        };

        var result = await _userManager.CreateAsync(user, vm.Password);

        if (result.Succeeded)
        {
            // Optionally assign a default role
            await _userManager.AddToRoleAsync(user, "User");

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        // Identity errors (e.g., "Email already taken")
        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }

    // GET /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    // POST /Account/Login
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = await _signInManager.PasswordSignInAsync(
            vm.Email, vm.Password,
            isPersistent: vm.RememberMe,
            lockoutOnFailure: true);  // count failed attempts

        if (result.Succeeded)
        {
            return LocalRedirect(returnUrl ?? "/");  // LocalRedirect prevents open redirect attacks
        }
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("", "Account locked out. Try again in 5 minutes.");
        }
        else
        {
            ModelState.AddModelError("", "Invalid email or password.");
        }

        return View(vm);
    }

    // POST /Account/Logout
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
```

---

## 8. Authorization Attributes

```csharp
// Require login
[Authorize]
public class TasksController : Controller { ... }

// Require specific role
[Authorize(Roles = "Admin")]
public IActionResult AdminPanel() => View();

// Require one of multiple roles
[Authorize(Roles = "Admin,Manager")]
public IActionResult Reports() => View();

// Allow unauthenticated in an otherwise locked controller
[Authorize]
public class TasksController : Controller
{
    [AllowAnonymous]
    public IActionResult Public() => View();  // accessible without login
}

// Policy-based (more flexible)
[Authorize(Policy = "CanDeleteTasks")]
public async Task<IActionResult> Delete(int id) { ... }

// Register policy in Program.cs
builder.Services.AddAuthorization(opt => {
    opt.AddPolicy("CanDeleteTasks", policy =>
        policy.RequireRole("Admin", "Manager")
              .RequireClaim("Department", "Engineering"));
});
```

---

## 9. Getting the Current User

```csharp
// In controller
using System.Security.Claims;

string? userId   = User.FindFirstValue(ClaimTypes.NameIdentifier); // user's Id
string? email    = User.FindFirstValue(ClaimTypes.Email);
string? name     = User.Identity?.Name;  // same as UserName
bool isAdmin     = User.IsInRole("Admin");
bool isLoggedIn  = User.Identity?.IsAuthenticated ?? false;

// Get full user from DB
var user = await _userManager.GetUserAsync(User);
string? fullName = user?.FullName;

// Always scope tasks to the current user
var myTasks = await _db.Tasks
    .Where(t => t.UserId == userId)
    .ToListAsync();
```

---

## Key Takeaways

- `UserManager<T>` handles user creation, password hashing, roles
- `SignInManager<T>` handles cookie-based login/logout
- Always call `LocalRedirect()` after login — `Redirect()` can be exploited
- `lockoutOnFailure: true` in `PasswordSignInAsync` prevents brute-force attacks
- Scope all data queries to the current user's Id — never trust the client
- Always use `await _userManager.CreateAsync(user, password)` — never set `PasswordHash` directly
- Extend `IdentityUser` for custom fields; extend `IdentityDbContext<T>` for the context

---

**Tomorrow Preview:** Day 12 covers Layouts, Partial Views, and ViewComponents — how to share UI elements across pages without repetition.
