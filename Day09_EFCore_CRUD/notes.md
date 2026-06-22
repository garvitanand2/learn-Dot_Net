# Day 09 — EF Core CRUD Operations

**Time estimate:** 60–75 minutes  
**Daily goal:** Perform Create, Read, Update, Delete using EF Core with async/await, and load related data with `Include()`.

---

## Why Async?

Database operations involve I/O — waiting for the disk or network. While waiting, the thread is blocked and can't handle other requests. `async/await` releases the thread during the wait, so your server can handle more concurrent users.

> **Analogy:** Synchronous = you stand at the coffee shop counter doing nothing while your coffee brews. Async = you sit down and read while they make it, then pick it up when it's ready. You (the thread) did useful work in between.

```csharp
// Synchronous — thread blocked during DB call
public IActionResult Index() {
    var tasks = _db.Tasks.ToList();  // thread WAITS here
    return View(tasks);
}

// Async — thread released during DB call
public async Task<IActionResult> Index() {
    var tasks = await _db.Tasks.ToListAsync();  // thread is FREE during DB call
    return View(tasks);
}
```

Always use async in MVC actions that touch the database.

---

## READ Operations

```csharp
// Get all — returns List<T>
var tasks = await _db.Tasks.ToListAsync();

// Filter first
var pending = await _db.Tasks
    .Where(t => !t.IsCompleted)
    .OrderByDescending(t => t.Priority)
    .ToListAsync();

// Get single by primary key — most efficient
var task = await _db.Tasks.FindAsync(id);
// Returns null if not found

// Get single by condition
var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
// Also returns null if not found

// Single — throws if 0 or more than 1 result
var task = await _db.Tasks.SingleOrDefaultAsync(t => t.Title == title);

// Check existence without loading data
bool exists = await _db.Tasks.AnyAsync(t => t.Id == id);

// Count
int count = await _db.Tasks.CountAsync(t => !t.IsCompleted);
```

---

## CREATE Operations

```csharp
// Add a single entity
var newTask = new TaskItem
{
    Title = "New task",
    Priority = 2,
    CreatedAt = DateTime.UtcNow
};

_db.Tasks.Add(newTask);           // adds to change tracker
await _db.SaveChangesAsync();     // writes to DB, sets newTask.Id
Console.WriteLine(newTask.Id);    // Id is now populated!

// Add multiple
var tasks = new List<TaskItem> { task1, task2, task3 };
await _db.Tasks.AddRangeAsync(tasks);
await _db.SaveChangesAsync();
```

---

## UPDATE Operations

```csharp
// Option A: Load → Modify → Save (recommended)
var task = await _db.Tasks.FindAsync(id);
if (task is null) return NotFound();

task.Title = "Updated title";
task.IsCompleted = true;
task.UpdatedAt = DateTime.UtcNow;
// No need to call Update() — EF Core detects changes automatically
await _db.SaveChangesAsync();

// Option B: Attach + Update (when you have a detached object from POST)
// Used after model binding in controller POST actions
var task = new TaskItem { Id = id, Title = "Updated", /* ... */ };
_db.Tasks.Update(task);  // marks ALL properties as modified
await _db.SaveChangesAsync();

// Option C: Update specific properties only
_db.Entry(task).Property(t => t.Title).IsModified = true;
_db.Entry(task).Property(t => t.Priority).IsModified = true;
await _db.SaveChangesAsync();  // only updates Title and Priority columns
```

---

## DELETE Operations

```csharp
// Load then remove
var task = await _db.Tasks.FindAsync(id);
if (task is null) return NotFound();

_db.Tasks.Remove(task);
await _db.SaveChangesAsync();

// Batch delete (EF Core 7+)
await _db.Tasks.Where(t => t.IsCompleted && t.UpdatedAt < DateTime.UtcNow.AddDays(-30))
    .ExecuteDeleteAsync();  // single SQL DELETE, no loading needed

// Soft delete (mark as deleted, don't actually remove)
task.IsDeleted = true;
task.DeletedAt = DateTime.UtcNow;
await _db.SaveChangesAsync();
```

---

## Include() — Loading Related Data

By default, EF Core doesn't load navigation properties (lazy loading is off). Use `Include()` to load them:

```csharp
// Load tasks WITH their categories (one SQL JOIN query)
var tasks = await _db.Tasks
    .Include(t => t.Category)
    .ToListAsync();

foreach (var t in tasks)
    Console.WriteLine($"{t.Title} in {t.Category?.Name ?? "No category"}");

// Multi-level: Include then ThenInclude
var tasks = await _db.Tasks
    .Include(t => t.Category)
    .Include(t => t.AssignedTo)
        .ThenInclude(u => u!.Department)  // load department of the assigned user
    .Include(t => t.Comments)
    .ToListAsync();

// Filtered include (EF Core 5+) — only load comments from this week
var tasks = await _db.Tasks
    .Include(t => t.Comments.Where(c => c.CreatedAt >= DateTime.Today.AddDays(-7)))
    .ToListAsync();
```

---

## A Complete CRUD Controller

```csharp
[Route("tasks")]
public class TasksController : Controller
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db) { _db = db; }

    // LIST
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var tasks = await _db.Tasks
            .Include(t => t.Category)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tasks);
    }

    // DETAIL
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var task = await _db.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (task is null) return NotFound();
        return View(task);
    }

    // CREATE GET
    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View();
    }

    // CREATE POST
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Priority,DueDate,CategoryId")] TaskItem model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            return View(model);
        }
        model.CreatedAt = DateTime.UtcNow;
        _db.Tasks.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Task '{model.Title}' created!";
        return RedirectToAction(nameof(Index));
    }

    // EDIT GET
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View(task);
    }

    // EDIT POST
    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Priority,IsCompleted,DueDate,CategoryId")] TaskItem model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            return View(model);
        }
        // Load and update to avoid overwriting CreatedAt
        var existing = await _db.Tasks.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Title       = model.Title;
        existing.Description = model.Description;
        existing.Priority    = model.Priority;
        existing.IsCompleted = model.IsCompleted;
        existing.DueDate     = model.DueDate;
        existing.CategoryId  = model.CategoryId;
        existing.UpdatedAt   = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Task deleted.";
        return RedirectToAction(nameof(Index));
    }
}
```

---

## Key Takeaways

- Always use `async/await` for database operations — use `ToListAsync()`, `FindAsync()`, `SaveChangesAsync()`
- `FindAsync(id)` is fastest for PK lookups — checks the cache first
- `FirstOrDefaultAsync` is for conditions; returns null if not found (never throws)
- EF Core tracks changes automatically — just modify the loaded entity, then call `SaveChangesAsync()`
- `Include()` prevents N+1 queries — load what you need in one query
- `Update()` marks ALL properties as modified — prefer loading then modifying instead
- Use `[Bind("Prop1,Prop2")]` to whitelist which form fields can be bound

---

**Tomorrow Preview:** Day 10 covers Forms and Model Binding in depth — how HTML form fields map to C# objects, anti-forgery tokens, and TempData flash messages.
