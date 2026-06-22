# Day 03 — Real-World Context: LINQ & Collections in ASP.NET MVC

## LINQ IS Your Database Query Language (Until Day 08)

In MVC controllers, you'll write LINQ on EF Core `DbSet<T>` objects. The syntax is identical to what you learned today — LINQ works the same on in-memory lists and database tables:

```csharp
// TasksController.cs
public async Task<IActionResult> Index(string? filter, string? category, int page = 1)
{
    var query = _db.Tasks
        .Where(t => t.UserId == currentUserId);   // always scope to current user

    // Dynamic filter — only apply if provided
    if (!string.IsNullOrEmpty(filter))
        query = query.Where(t => t.Title.Contains(filter));

    if (!string.IsNullOrEmpty(category))
        query = query.Where(t => t.Category == category);

    var tasks = await query
        .OrderByDescending(t => t.CreatedAt)
        .Skip((page - 1) * 10)
        .Take(10)
        .ToListAsync();              // .ToList() for memory, .ToListAsync() for database

    return View(tasks);
}
```

The key insight: you can build up a LINQ query step by step (because it's deferred) and only execute it once at the end with `.ToListAsync()`.

---

## GroupBy Powers Dashboard Stats

```csharp
// Dashboard showing task statistics
public async Task<IActionResult> Dashboard()
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var tasks = await _db.Tasks.Where(t => t.UserId == userId).ToListAsync();

    var viewModel = new DashboardViewModel
    {
        TotalTasks = tasks.Count,
        CompletedTasks = tasks.Count(t => t.IsCompleted),
        OverdueTasks = tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.UtcNow),

        // Dictionary for chart data
        TasksByPriority = tasks
            .GroupBy(t => t.Priority)
            .ToDictionary(g => g.Key.ToString(), g => g.Count()),

        // This week's completions
        CompletionsThisWeek = tasks
            .Where(t => t.CompletedAt >= DateTime.UtcNow.AddDays(-7))
            .GroupBy(t => t.CompletedAt!.Value.DayOfWeek.ToString())
            .ToDictionary(g => g.Key, g => g.Count())
    };

    return View(viewModel);
}
```

---

## Dictionary for Caching and Lookup Tables

```csharp
// In-memory cache for category colors (avoid repeated DB lookups)
private static readonly Dictionary<string, string> CategoryColors = new()
{
    ["Work"]     = "#3B82F6",
    ["Personal"] = "#10B981",
    ["Shopping"] = "#F59E0B",
    ["Health"]   = "#EF4444",
};

// In a view model — category stats for sidebar
public Dictionary<string, int> CategoryCounts { get; set; } = new();

// In controller
viewModel.CategoryCounts = tasks
    .GroupBy(t => t.Category ?? "Uncategorized")
    .ToDictionary(g => g.Key, g => g.Count());
```

---

## Generic Repository Pattern (Preview of Day 14)

```csharp
// The generic pattern you learned today is the foundation of Day 14's Repository pattern
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

// Concrete implementation
public class TaskRepository : IRepository<TaskItem>
{
    private readonly AppDbContext _db;
    public TaskRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
        => await _db.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
    // ...
}
```

The `where T : class` constraint is the generic constraint you learned today.

---

## Real Scenarios

**E-commerce (Amazon-like):** Product search uses a LINQ chain almost identical to Exercise 3 — filter by category, price range, rating; sort by relevance; paginate. The real version runs against a SQL database via EF Core, but the C# code looks the same.

**Analytics dashboard:** `GroupBy` powers every chart in admin dashboards — sales by day, orders by region, users by plan tier. You'll use `.ToDictionary()` to convert LINQ results into data the JavaScript chart library can consume.

**Notification system:** `List<Notification>` with LINQ `.Where(n => !n.IsRead && n.UserId == userId).OrderByDescending(n => n.CreatedAt).Take(10)` — exactly the patterns from today.

---

## Connecting to Future Days

- **Day 08:** `DbSet<T>` IS `IQueryable<T>`. All LINQ from today works on it. The difference is that `ToListAsync()` translates your LINQ to SQL and runs it on the database.
- **Day 09:** `Include()` is a LINQ method for loading related entities (JOIN in SQL).
- **Day 13:** API endpoints return `IEnumerable<T>` — the same collections and LINQ queries, serialized to JSON.
- **Day 14:** `IRepository<T>` uses the generic constraint syntax you practiced today.

LINQ is the most-typed thing in an MVC codebase. Invest in understanding it fully today.
