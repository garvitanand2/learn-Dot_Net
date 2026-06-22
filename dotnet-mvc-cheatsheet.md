# .NET MVC Cheat Sheet — All 15 Days

Quick reference for all syntax covered in the course. Copy-paste ready.

---

## C# Types & Variables (Day 01)

```csharp
// Value types
int age = 25;
double price = 9.99;
bool isActive = true;
char grade = 'A';

// Reference types
string name = "Alice";
string? nullableName = null;   // nullable reference type

// Type conversion
int x = int.Parse("42");                  // throws on failure
bool ok = int.TryParse("42", out int y);  // safe parse

// String interpolation
string msg = $"Hello, {name}! Age: {age}";

// Null coalescing
string display = nullableName ?? "Unknown";      // default if null
int? len = nullableName?.Length;                 // null if nullableName is null
```

---

## Control Flow (Day 01)

```csharp
// if / else
if (age >= 18) { Console.WriteLine("Adult"); }
else { Console.WriteLine("Minor"); }

// switch expression (modern)
string label = age switch {
    < 13 => "Child",
    < 18 => "Teen",
    _    => "Adult"
};

// for / while / foreach
for (int i = 0; i < 5; i++) { }
while (condition) { }
foreach (var item in collection) { }
```

---

## OOP (Day 02)

```csharp
// Class with properties
public class Product {
    public int Id { get; set; }                  // auto-property
    public string Name { get; set; } = string.Empty;

    private decimal _price;
    public decimal Price {                        // full property
        get => _price;
        set => _price = value >= 0 ? value : 0;
    }

    public Product(int id, string name, decimal price) {
        Id = id; Name = name; Price = price;
    }

    public virtual string Describe() => $"{Name} costs ${Price}";
}

// Inheritance
public class DigitalProduct : Product {
    public string DownloadUrl { get; set; } = "";
    public DigitalProduct(int id, string name, decimal price, string url)
        : base(id, name, price) { DownloadUrl = url; }

    public override string Describe() => base.Describe() + " (Digital)";
}

// Interface
public interface IShippable {
    double WeightKg { get; }
    decimal CalculateShipping();
}

// Static class
public static class TaxHelper {
    public static decimal AddTax(decimal price, double rate = 0.1)
        => price * (1 + (decimal)rate);
}
```

---

## Collections & LINQ (Day 03)

```csharp
// List
var nums = new List<int> { 3, 1, 4, 1, 5 };
nums.Add(9);
nums.Remove(1);         // removes first 1

// Dictionary
var dict = new Dictionary<string, int> { ["Alice"] = 90, ["Bob"] = 85 };
dict["Carol"] = 92;
if (dict.TryGetValue("Alice", out int score)) { }

// LINQ
var products = new List<Product>();

var cheap    = products.Where(p => p.Price < 50).ToList();
var names    = products.Select(p => p.Name).ToList();
var sorted   = products.OrderBy(p => p.Price).ToList();
var first    = products.FirstOrDefault(p => p.Name == "Book");
int count    = products.Count(p => p.Price > 10);
bool hasAny  = products.Any(p => p.Price == 0);

// Chained
var result = products
    .Where(p => p.Price > 0)
    .OrderByDescending(p => p.Price)
    .Select(p => new { p.Name, p.Price })
    .Take(5)
    .ToList();
```

---

## ASP.NET MVC — Program.cs (Day 04)

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
// Register services here (Day 14)

var app = builder.Build();

if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();   // must come before UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

---

## Controllers & Routing (Day 05)

```csharp
[Route("products")]
public class ProductsController : Controller {

    // GET /products
    [HttpGet("")]
    public IActionResult Index() => View();

    // GET /products/5
    [HttpGet("{id:int}")]
    public IActionResult Details(int id) {
        if (id <= 0) return BadRequest();
        return View();
    }

    // POST /products
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product model) {
        if (!ModelState.IsValid) return View(model);
        return RedirectToAction(nameof(Index));
    }

    // Return JSON
    [HttpGet("api")]
    public IActionResult GetJson() => Json(new { ok = true });
}
```

---

## Razor Views (Day 06)

```razor
@* Top of .cshtml file *@
@model IEnumerable<Product>

@* Expression *@
<p>Total: @Model.Count()</p>

@* Block *@
@if (Model.Any()) {
    foreach (var p in Model) {
        <div>@p.Name — $@p.Price</div>
    }
} else {
    <p>No products.</p>
}

@* Tag Helpers *@
<a asp-controller="Products" asp-action="Details" asp-route-id="@p.Id">
    View
</a>

<form asp-action="Create" method="post">
    <input asp-for="Name" />
    <span asp-validation-for="Name" class="text-danger"></span>
    <button type="submit">Save</button>
</form>
```

---

## Data Annotations & Validation (Day 07)

```csharp
public class TaskItem {
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = "";

    [Range(1, 5, ErrorMessage = "Priority must be 1–5")]
    public int Priority { get; set; }

    [EmailAddress]
    public string? AssigneeEmail { get; set; }

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }
}

// In Controller
if (!ModelState.IsValid) {
    return View(model);   // re-show form with errors
}
```

---

## Entity Framework Core (Day 08 & 09)

```csharp
// DbContext
public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaskItem> Tasks { get; set; }
}

// appsettings.json
// "ConnectionStrings": { "Default": "Data Source=app.db" }

// Program.cs — register EF
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Migrations (run in terminal)
// dotnet ef migrations add InitialCreate
// dotnet ef database update

// CRUD (async)
public async Task<IActionResult> Index() {
    var tasks = await _db.Tasks.ToListAsync();
    return View(tasks);
}

public async Task<IActionResult> Create(TaskItem model) {
    _db.Tasks.Add(model);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}

public async Task<IActionResult> Edit(int id, TaskItem model) {
    _db.Tasks.Update(model);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}

public async Task<IActionResult> Delete(int id) {
    var task = await _db.Tasks.FindAsync(id);
    if (task != null) { _db.Tasks.Remove(task); await _db.SaveChangesAsync(); }
    return RedirectToAction(nameof(Index));
}

// Include related data
var tasks = await _db.Tasks.Include(t => t.Category).ToListAsync();
```

---

## Forms & Model Binding (Day 10)

```razor
<form asp-action="Create" asp-controller="Tasks" method="post">
    @Html.AntiForgeryToken()
    <input asp-for="Title" class="form-control" />
    <select asp-for="Priority" asp-items="ViewBag.Priorities"></select>
    <button type="submit">Create Task</button>
</form>
```

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Title,Priority,DueDate")] TaskItem model) {
    if (!ModelState.IsValid) return View(model);
    _db.Tasks.Add(model);
    await _db.SaveChangesAsync();
    TempData["Success"] = "Task created!";
    return RedirectToAction(nameof(Index));
}
```

---

## ASP.NET Core Identity (Day 11)

```csharp
// Program.cs
builder.Services.AddDefaultIdentity<IdentityUser>(opt => {
    opt.Password.RequireDigit = true;
    opt.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

// Protect an action
[Authorize]
public IActionResult Dashboard() => View();

// Protect for role
[Authorize(Roles = "Admin")]
public IActionResult AdminPanel() => View();

// Get current user in controller
var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
var userName = User.Identity?.Name;
```

---

## Layouts, Partials & ViewComponents (Day 12)

```razor
@* In _Layout.cshtml — define a section slot *@
@RenderSection("Scripts", required: false)

@* In a view — fill the section *@
@section Scripts {
    <script>console.log("page loaded");</script>
}

@* Render a partial view *@
<partial name="_TaskCard" model="task" />

@* Render a ViewComponent *@
@await Component.InvokeAsync("TaskSummary", new { userId = userId })
```

```csharp
// ViewComponent class
public class TaskSummaryViewComponent : ViewComponent {
    private readonly AppDbContext _db;
    public TaskSummaryViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync(string userId) {
        var count = await _db.Tasks.CountAsync(t => t.UserId == userId);
        return View(count);
    }
}
```

---

## Web API (Day 13)

```csharp
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase {

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        => await _db.Tasks.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetById(int id) {
        var task = await _db.Tasks.FindAsync(id);
        return task == null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskItem task) {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskItem task) {
        if (id != task.Id) return BadRequest();
        _db.Entry(task).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
```

---

## Dependency Injection & Services (Day 14)

```csharp
// Interface
public interface ITaskService {
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task CreateAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
}

// Implementation
public class TaskService : ITaskService {
    private readonly AppDbContext _db;
    public TaskService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
        => await _db.Tasks.ToListAsync();
    // ... other methods
}

// Register in Program.cs
builder.Services.AddScoped<ITaskService, TaskService>();

// Inject into controller
public class TasksController : Controller {
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService) => _taskService = taskService;
}
```

---

## Lifetimes Comparison

| Lifetime | Method | New instance per... | Use for... |
|----------|--------|---------------------|------------|
| Transient | `AddTransient` | Every injection | Lightweight, stateless |
| Scoped | `AddScoped` | HTTP request | EF Core DbContext, services |
| Singleton | `AddSingleton` | App lifetime | Config, caches |

---

## Common CLI Commands

```bash
# Create projects
dotnet new console -n MyApp
dotnet new mvc -n MyMvcApp
dotnet new webapi -n MyApi

# Run & build
dotnet run
dotnet build
dotnet watch run           # hot reload

# NuGet packages
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Swashbuckle.AspNetCore

# EF Core migrations
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef migrations remove            # undo last migration

# Test
dotnet test
```
