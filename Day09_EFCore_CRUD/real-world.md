# Day 09 — Real-World Context: EF Core CRUD in Production

## The Repository Pattern Wraps CRUD

In production, CRUD operations are usually wrapped in a repository or service layer (Day 14). But the underlying EF Core calls are identical:

```csharp
// Services/TaskService.cs — wraps EF Core for the controller
public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public TaskService(AppDbContext db, ICurrentUserService currentUser) {
        _db = db; _currentUser = currentUser;
    }

    public async Task<IEnumerable<TaskItem>> GetForCurrentUserAsync(
        string? status = null, int page = 1, int pageSize = 10)
    {
        var query = _db.Tasks
            .Include(t => t.Category)
            .Where(t => t.UserId == _currentUser.UserId && !t.IsDeleted);

        if (status == "pending")   query = query.Where(t => !t.IsCompleted);
        if (status == "completed") query = query.Where(t => t.IsCompleted);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
```

---

## Optimistic Concurrency

What happens when two users edit the same task simultaneously?

```csharp
// Add to TaskItem model
[Timestamp]
public byte[] RowVersion { get; set; } = Array.Empty<byte>();

// In controller edit action
try {
    await _db.SaveChangesAsync();
} catch (DbUpdateConcurrencyException) {
    // Another user saved changes between when you loaded and when you saved
    // Options: merge, reject, show conflict UI
    ModelState.AddModelError("", "This task was modified by someone else. Please reload.");
    return View(model);
}
```

---

## Connection Resilience for Production

Production databases occasionally have transient failures:

```csharp
// Program.cs — add retry logic for SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions => {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    }));
```

---

## Soft Delete — The Production Standard

Hard deleting records breaks audit trails and foreign key references:

```csharp
// Global query filter — automatically excludes soft-deleted from ALL queries
modelBuilder.Entity<TaskItem>().HasQueryFilter(t => !t.IsDeleted);

// Now _db.Tasks.ToListAsync() NEVER returns deleted tasks
// To include deleted (admin views): _db.Tasks.IgnoreQueryFilters().ToListAsync()

// Soft delete helper
public async Task SoftDeleteAsync(int id)
{
    await _db.Tasks.Where(t => t.Id == id)
        .ExecuteUpdateAsync(s => s
            .SetProperty(t => t.IsDeleted, true)
            .SetProperty(t => t.DeletedAt, DateTime.UtcNow));
}
```

---

## Projection for Performance

Loading full entities when you only need a few fields wastes bandwidth:

```csharp
// Bad — loads all columns from DB
var tasks = await _db.Tasks.ToListAsync();
var titles = tasks.Select(t => t.Title).ToList();

// Good — SELECT only Title from DB
var titles = await _db.Tasks
    .Select(t => t.Title)
    .ToListAsync();

// Good — project to a DTO
var summaries = await _db.Tasks
    .Select(t => new TaskSummaryDto(t.Id, t.Title, t.IsCompleted, t.Category!.Name))
    .ToListAsync();
```

---

## Connecting to Future Days

- **Day 10:** Model binding fills a `TaskItem` from form fields. THEN `ModelState.IsValid` checks annotations. THEN `_db.Tasks.Add(model)` saves it. These three systems work in sequence.
- **Day 11:** `Where(t => t.UserId == currentUserId)` — you always scope queries to the logged-in user's data. This requires the `UserId` property on `TaskItem`.
- **Day 13:** Web API actions do the same EF Core calls but return `Json(tasks)` instead of `View(tasks)`.
- **Day 14:** The controller calls `_taskService.GetAllAsync()` instead of `_db.Tasks.ToListAsync()` directly — same data, wrapped in a service for testability.
