// Day 14 — Dependency Injection: Complete Solutions

Console.WriteLine("── Day 14 Solutions: Dependency Injection ──\n");

// ── SOLUTION 1 & 5 — Complete Service + Repository Chain ─────────────────────
Console.WriteLine("=== SOLUTION 1+5: Full Service Layer Code ===");
Console.WriteLine(@"
// ─── IRepository<T> ─────────────────────────────────────────────────────────
// Repositories/IRepository.cs
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<int> SaveChangesAsync();
}

// ─── EfRepository<T> ────────────────────────────────────────────────────────
// Repositories/EfRepository.cs
public class EfRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public EfRepository(AppDbContext db) { _db = db; _set = db.Set<T>(); }

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task AddAsync(T entity) { await _set.AddAsync(entity); }
    public async Task UpdateAsync(T entity) { _set.Update(entity); }
    public async Task DeleteAsync(int id) { var e = await GetByIdAsync(id); if (e != null) _set.Remove(e); }
    public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();
}

// ─── ITaskRepository ────────────────────────────────────────────────────────
// Repositories/ITaskRepository.cs
public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetByUserAsync(string userId, bool includeCategory = true);
}

// ─── TaskRepository ──────────────────────────────────────────────────────────
// Repositories/TaskRepository.cs
public class TaskRepository : EfRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<TaskItem>> GetByUserAsync(string userId, bool includeCategory = true)
    {
        var query = _set.Where(t => t.UserId == userId && !t.IsDeleted);
        if (includeCategory) query = query.Include(t => t.Category);
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }
}

// ─── ITaskService ────────────────────────────────────────────────────────────
// Services/ITaskService.cs
public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1);
    Task<TaskItem?> GetByIdAsync(int id, string userId);
    Task<TaskItem> CreateAsync(CreateTaskViewModel vm, string userId);
    Task UpdateAsync(int id, EditTaskViewModel vm, string userId);
    Task DeleteAsync(int id, string userId);
    Task<TaskStats> GetStatsAsync(string userId);
}

// ─── TaskService ─────────────────────────────────────────────────────────────
// Services/TaskService.cs
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;
    private readonly IEmailService _email;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repo, IEmailService email, ILogger<TaskService> logger)
    {
        _repo  = repo;
        _email = email;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1)
    {
        const int pageSize = 10;
        var tasks = await _repo.GetByUserAsync(userId);
        if (status == ""pending"")   tasks = tasks.Where(t => !t.IsCompleted);
        if (status == ""completed"") tasks = tasks.Where(t => t.IsCompleted);
        return tasks.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public async Task<TaskItem?> GetByIdAsync(int id, string userId)
    {
        var task = await _repo.GetByIdAsync(id);
        if (task is null || task.UserId != userId)
        {
            _logger.LogWarning(""Task {Id} not found for user {UserId}"", id, userId);
            return null;
        }
        return task;
    }

    public async Task<TaskItem> CreateAsync(CreateTaskViewModel vm, string userId)
    {
        var task = new TaskItem
        {
            Title       = vm.Title,
            Description = vm.Description,
            Priority    = vm.Priority,
            DueDate     = vm.DueDate,
            CategoryId  = vm.CategoryId,
            UserId      = userId,
            CreatedAt   = DateTime.UtcNow,
        };
        await _repo.AddAsync(task);
        await _repo.SaveChangesAsync();
        _logger.LogInformation(""Task {Id} created by user {UserId}"", task.Id, userId);
        return task;
    }

    public async Task UpdateAsync(int id, EditTaskViewModel vm, string userId)
    {
        var task = await GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException($""Task {id} not found"");
        task.Title       = vm.Title;
        task.Description = vm.Description;
        task.Priority    = vm.Priority;
        task.IsCompleted = vm.IsCompleted;
        task.DueDate     = vm.DueDate;
        task.UpdatedAt   = DateTime.UtcNow;
        await _repo.UpdateAsync(task);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var task = await GetByIdAsync(id, userId)
            ?? throw new KeyNotFoundException($""Task {id} not found"");
        task.IsDeleted = true;
        task.DeletedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(task);
        await _repo.SaveChangesAsync();
    }

    public async Task<TaskStats> GetStatsAsync(string userId)
    {
        var tasks = (await _repo.GetByUserAsync(userId)).ToList();
        return new TaskStats(
            Total:     tasks.Count,
            Completed: tasks.Count(t => t.IsCompleted),
            Overdue:   tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today)
        );
    }
}

// ─── TasksController ─────────────────────────────────────────────────────────
[Authorize]
[Route(""tasks"")]
public class TasksController : Controller
{
    private readonly ITaskService _taskService;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public TasksController(ITaskService taskService) => _taskService = taskService;

    [HttpGet("""")]
    public async Task<IActionResult> Index(string? status = null, int page = 1)
    {
        var tasks = await _taskService.GetAllAsync(GetUserId(), status, page);
        return View(tasks);
    }

    [HttpGet(""create"")]
    public IActionResult Create() => View();

    [HttpPost("""")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTaskViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await _taskService.CreateAsync(vm, GetUserId());
        TempData[""Success""] = ""Task created!"";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet(""{id:int}/edit"")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _taskService.GetByIdAsync(id, GetUserId());
        if (task is null) return NotFound();
        var vm = new EditTaskViewModel { Title = task.Title, Priority = task.Priority, DueDate = task.DueDate, IsCompleted = task.IsCompleted };
        return View(vm);
    }

    [HttpPost(""{id:int}/edit"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTaskViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await _taskService.UpdateAsync(id, vm, GetUserId());
        TempData[""Success""] = ""Task updated!"";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""{id:int}/delete"")] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskService.DeleteAsync(id, GetUserId());
        TempData[""Success""] = ""Task deleted!"";
        return RedirectToAction(nameof(Index));
    }
}

// ─── Program.cs registrations ─────────────────────────────────────────────────
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddTransient<IEmailService, ConsoleEmailService>();
");

// ── SOLUTION 2 — Logging ──────────────────────────────────────────────────────
Console.WriteLine("\n=== SOLUTION 2: Logging in TaskService ===");
Console.WriteLine("Structured logging injected via ILogger<TaskService>.");
Console.WriteLine("In Development, output appears in the console terminal.");
Console.WriteLine("Production: configure Serilog or Application Insights.");

// ── SOLUTION 3 — Email Service ────────────────────────────────────────────────
Console.WriteLine("\n=== SOLUTION 3: ConsoleEmailService ===");
Console.WriteLine(@"
// Services/IEmailService.cs
public interface IEmailService
{
    Task SendTaskCreatedAsync(string userEmail, string taskTitle);
    Task SendTaskReminderAsync(string userEmail, string taskTitle, DateTime dueDate);
}

// Services/ConsoleEmailService.cs  (swap for SmtpEmailService in production)
public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;
    public ConsoleEmailService(ILogger<ConsoleEmailService> logger) => _logger = logger;

    public Task SendTaskCreatedAsync(string userEmail, string taskTitle)
    {
        _logger.LogInformation(""[EMAIL] Task '{Title}' created — notifying {Email}"", taskTitle, userEmail);
        Console.WriteLine($""[EMAIL] Task '{taskTitle}' created — sent to {userEmail}"");
        return Task.CompletedTask;
    }

    public Task SendTaskReminderAsync(string userEmail, string taskTitle, DateTime dueDate)
    {
        Console.WriteLine($""[EMAIL] Reminder: '{taskTitle}' due {dueDate:MMM dd}"");
        return Task.CompletedTask;
    }
}

// Services/SmtpEmailService.cs  (production swap — no changes in TaskService or controller)
public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _config;
    public SmtpEmailService(IConfiguration config) => _config = config;

    public async Task SendTaskCreatedAsync(string userEmail, string taskTitle)
    {
        // Real SMTP implementation here — TaskService doesn't care which version runs
        using var client = new SmtpClient(_config[""Smtp:Host""], int.Parse(_config[""Smtp:Port""]!));
        // ... send email
        await Task.CompletedTask;
    }
}

// To swap to real SMTP: just change one line in Program.cs
// builder.Services.AddTransient<IEmailService, ConsoleEmailService>();  // dev
// builder.Services.AddTransient<IEmailService, SmtpEmailService>();     // prod
");

// ── SOLUTION 4 — Captive Dependency Bug ──────────────────────────────────────
Console.WriteLine("\n=== SOLUTION 4: Captive Dependency Explanation ===");
Console.WriteLine(@"
/*
 PROBLEM: Captive Dependency

 AddSingleton<IStatisticsService, StatisticsService>()
     → StatisticsService holds AppDbContext
     → AppDbContext is Scoped (lives one request)
     → Singleton lives forever
     → Singleton holds a reference to a DEAD Scoped instance after request ends
     → Runtime exception: ""Cannot access a disposed object""

 RULE: Never inject a shorter-lived service into a longer-lived one.

       Singleton → can inject → Singleton only
       Scoped    → can inject → Singleton, Scoped
       Transient → can inject → Singleton, Scoped, Transient

 FIX 1 (easiest): Change StatisticsService lifetime to Scoped
   builder.Services.AddScoped<IStatisticsService, StatisticsService>();

 FIX 2 (if truly needs Singleton): Inject IServiceScopeFactory, create scope on demand
   public class StatisticsService : IStatisticsService
   {
       private readonly IServiceScopeFactory _scopeFactory;
       public StatisticsService(IServiceScopeFactory factory) => _scopeFactory = factory;

       public async Task<int> GetTotalTaskCountAsync()
       {
           using var scope = _scopeFactory.CreateScope();
           var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
           return await db.Tasks.CountAsync();
       }
   }
*/
");

Console.WriteLine("\n✓ All Day 14 exercises complete!");

record TaskStats(int Total, int Completed, int Overdue);
