# Day 14 — Dependency Injection & Services

**Time estimate:** 60–75 minutes  
**Daily goal:** Understand DI, create service classes with interfaces, and restructure your app so controllers depend on abstractions rather than concrete implementations.

---

## What is Dependency Injection?

DI is a design pattern where objects receive their dependencies from the outside rather than creating them internally.

> **Analogy:** A chef (Controller) needs a knife (dependency). Without DI: chef buys their own knife (tightly coupled — must choose brand, handle failure). With DI: the restaurant (DI container) provides the knife when the chef arrives. The chef just says "give me something that cuts" (interface) — they don't care if it's a German knife or Japanese knife (implementation).

```csharp
// WITHOUT DI — tightly coupled
public class TasksController : Controller
{
    private readonly AppDbContext _db = new AppDbContext(/* need options somehow */);
    // Problem: can't swap implementation, can't unit test without real DB
}

// WITH DI — loosely coupled
public class TasksController : Controller
{
    private readonly ITaskService _taskService;

    // DI container injects the service when creating the controller
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;  // controller doesn't know HOW tasks are stored
    }
}
```

---

## Service Lifetimes

| Lifetime | Created | Destroyed | Use for |
|----------|---------|-----------|---------|
| `Transient` | Every time injected | End of scope | Lightweight, stateless services |
| `Scoped` | Once per HTTP request | End of request | EF Core DbContext, per-request state |
| `Singleton` | Once for app lifetime | App shutdown | Caches, config, thread-safe services |

```csharp
// Program.cs — register services
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();  // new instance each inject
builder.Services.AddScoped<ITaskService, TaskService>();         // once per HTTP request
builder.Services.AddSingleton<ICacheService, MemoryCacheService>(); // shared forever
```

---

## Creating a Service with Interface

```csharp
// Services/ITaskService.cs — the contract
public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1);
    Task<TaskItem?> GetByIdAsync(int id, string userId);
    Task<TaskItem> CreateAsync(CreateTaskDto dto, string userId);
    Task UpdateAsync(int id, UpdateTaskDto dto, string userId);
    Task DeleteAsync(int id, string userId);
    Task<TaskStats> GetStatsAsync(string userId);
}

// Services/TaskService.cs — the implementation
public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskService> _logger;

    public TaskService(AppDbContext db, ILogger<TaskService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1)
    {
        const int pageSize = 10;
        var query = _db.Tasks
            .Include(t => t.Category)
            .Where(t => t.UserId == userId && !t.IsDeleted);

        if (status == "pending")   query = query.Where(t => !t.IsCompleted);
        if (status == "completed") query = query.Where(t => t.IsCompleted);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id, string userId)
    {
        return await _db.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<TaskItem> CreateAsync(CreateTaskDto dto, string userId)
    {
        var task = new TaskItem
        {
            Title       = dto.Title,
            Description = dto.Description,
            Priority    = dto.Priority,
            DueDate     = dto.DueDate,
            CategoryId  = dto.CategoryId,
            UserId      = userId,
            CreatedAt   = DateTime.UtcNow,
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Task {Id} created by user {UserId}", task.Id, userId);
        return task;
    }

    public async Task UpdateAsync(int id, UpdateTaskDto dto, string userId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId)
            ?? throw new KeyNotFoundException($"Task {id} not found");
        task.Title       = dto.Title;
        task.Description = dto.Description;
        task.Priority    = dto.Priority;
        task.IsCompleted = dto.IsCompleted;
        task.DueDate     = dto.DueDate;
        task.UpdatedAt   = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId)
            ?? throw new KeyNotFoundException($"Task {id} not found");
        task.IsDeleted  = true;
        task.DeletedAt  = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<TaskStats> GetStatsAsync(string userId)
    {
        var tasks = await _db.Tasks
            .Where(t => t.UserId == userId && !t.IsDeleted)
            .ToListAsync();
        return new TaskStats(
            Total:     tasks.Count,
            Completed: tasks.Count(t => t.IsCompleted),
            Overdue:   tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today)
        );
    }
}
```

---

## Clean Controller with DI

```csharp
[Authorize]
[Route("tasks")]
public class TasksController : Controller
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("")]
    public async Task<IActionResult> Index(string? status = null, int page = 1)
    {
        var tasks = await _taskService.GetAllAsync(GetUserId(), status, page);
        return View(tasks);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _taskService.CreateAsync(dto, GetUserId());
        TempData["Success"] = "Task created!";
        return RedirectToAction(nameof(Index));
    }
}
```

---

## Repository Pattern

A Repository wraps data access in an abstraction. More focused than a general service:

```csharp
// Generic repository interface
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<int> SaveChangesAsync();
}

// Generic implementation
public class EfRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public EfRepository(AppDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public async Task UpdateAsync(T entity) => _set.Update(entity);
    public async Task DeleteAsync(int id) { var e = await GetByIdAsync(id); if (e != null) _set.Remove(e); }
    public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();
}

// Specific repository with custom queries
public class TaskRepository : EfRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<TaskItem>> GetByUserAsync(string userId)
        => await _set.Where(t => t.UserId == userId && !t.IsDeleted)
                     .Include(t => t.Category)
                     .OrderByDescending(t => t.CreatedAt)
                     .ToListAsync();
}

// Register
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
```

---

## Key Takeaways

- DI = "tell me what you need, I'll provide it" — the framework wires everything together
- Use `Scoped` for EF Core and per-request services (most common)
- Use `Singleton` only for thread-safe, stateless services (caches, config)
- Controllers should depend on interfaces (`ITaskService`), not concrete classes (`TaskService`)
- Service classes own business logic; Controllers orchestrate service calls and return Views
- The DI container automatically resolves transitive dependencies (e.g., `TaskService` needs `AppDbContext` — DI handles that too)

---

**Tomorrow Preview:** Day 15 is the capstone — you'll build the complete Task Manager app combining everything from all 14 days.
