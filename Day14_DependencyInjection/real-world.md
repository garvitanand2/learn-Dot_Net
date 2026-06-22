# Day 14 — Real-World Context: DI in Production MVC Apps

## Why DI Matters at Scale

Large .NET apps typically have 50–200 registered services. The DI container manages their creation, wiring, and cleanup automatically. Without DI, a single feature change (e.g., swapping email providers) could require editing dozens of files.

---

## Production Program.cs Service Registration

```csharp
var builder = WebApplication.CreateBuilder(args);

// Infrastructure
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Services
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Notifications — swap implementation per environment
if (builder.Environment.IsDevelopment())
    builder.Services.AddTransient<IEmailService, ConsoleEmailService>();
else
    builder.Services.AddTransient<IEmailService, SendGridEmailService>();

// Caching — Singleton because it's shared state
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
builder.Services.AddMemoryCache();

// HttpClient for external APIs
builder.Services.AddHttpClient<IWeatherService, WeatherService>(client => {
    client.BaseAddress = new Uri("https://api.open-meteo.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();
```

---

## Constructor Injection — The Pattern You'll Use 95% of the Time

```csharp
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;
    private readonly IEmailService _email;
    private readonly ILogger<TaskService> _logger;
    private readonly IMemoryCache _cache;

    // DI container sees the constructor and resolves every parameter automatically
    public TaskService(
        ITaskRepository repo,
        IEmailService email,
        ILogger<TaskService> logger,
        IMemoryCache cache)
    {
        _repo   = repo;
        _email  = email;
        _logger = logger;
        _cache  = cache;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(string userId)
    {
        var cacheKey = $"tasks_{userId}";
        
        if (_cache.TryGetValue(cacheKey, out IEnumerable<TaskItem>? cached))
        {
            _logger.LogDebug("Cache hit for user {UserId}", userId);
            return cached!;
        }

        var tasks = await _repo.GetByUserAsync(userId);
        _cache.Set(cacheKey, tasks, TimeSpan.FromMinutes(5));
        return tasks;
    }
}
```

---

## Action Injection (Rare, but Useful)

When you need a service in only one action (not the whole controller), avoid polluting the constructor:

```csharp
public class ReportsController : Controller
{
    private readonly ITaskService _taskService;
    public ReportsController(ITaskService taskService) => _taskService = taskService;

    // IReportExporter only needed here — inject via [FromServices]
    public async Task<IActionResult> Export(
        [FromServices] IReportExporter exporter,
        string format = "pdf")
    {
        var tasks = await _taskService.GetAllAsync(GetUserId());
        var bytes = await exporter.ExportAsync(tasks, format);
        return File(bytes, "application/pdf", "tasks.pdf");
    }
}
```

---

## Keyed Services (.NET 8+)

When you need multiple implementations of the same interface:

```csharp
// Register with a key
builder.Services.AddKeyedTransient<IStorageService, LocalStorageService>("local");
builder.Services.AddKeyedTransient<IStorageService, AzureBlobStorageService>("azure");

// Inject by key
public class FileController : Controller
{
    private readonly IStorageService _storage;

    public FileController(
        [FromKeyedServices("azure")] IStorageService storage)
    {
        _storage = storage;
    }
}
```

---

## IServiceScopeFactory — The Escape Hatch

For background services (`IHostedService`) that need to use Scoped services:

```csharp
public class TaskReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaskReminderBackgroundService> _logger;

    public TaskReminderBackgroundService(IServiceScopeFactory sf, ILogger<TaskReminderBackgroundService> log)
    {
        _scopeFactory = sf;
        _logger = log;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await SendRemindersAsync();
            await Task.Delay(TimeSpan.FromHours(1), ct);
        }
    }

    private async Task SendRemindersAsync()
    {
        // BackgroundService is Singleton — must create its own scope for Scoped services
        using var scope = _scopeFactory.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var overdueTasks = await taskService.GetOverdueAsync();
        foreach (var task in overdueTasks)
            await emailService.SendReminderAsync(task.UserEmail, task.Title, task.DueDate!.Value);

        _logger.LogInformation("Sent {Count} reminders", overdueTasks.Count());
    }
}

// Register
builder.Services.AddHostedService<TaskReminderBackgroundService>();
```

---

## Unit Testing with DI (the Real Payoff)

The reason we depend on interfaces is so we can swap the real DB for a fake in tests:

```csharp
// Tests/TaskServiceTests.cs
public class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_LogsAndReturnsTask()
    {
        // Arrange — fake everything except the service under test
        var mockRepo   = Substitute.For<ITaskRepository>();  // NSubstitute
        var mockEmail  = Substitute.For<IEmailService>();
        var mockLogger = Substitute.For<ILogger<TaskService>>();
        var mockCache  = Substitute.For<IMemoryCache>();

        mockRepo.AddAsync(Arg.Any<TaskItem>()).Returns(Task.CompletedTask);
        mockRepo.SaveChangesAsync().Returns(1);

        var service = new TaskService(mockRepo, mockEmail, mockLogger, mockCache);
        var vm      = new CreateTaskViewModel { Title = "Test", Priority = 3 };

        // Act
        var result = await service.CreateAsync(vm, "user-1");

        // Assert
        Assert.Equal("Test", result.Title);
        await mockRepo.Received(1).AddAsync(Arg.Any<TaskItem>());
        await mockRepo.Received(1).SaveChangesAsync();
    }
}
```

Without DI (controller using `new AppDbContext()` directly), this test would require a real database.

---

## Service Layer Responsibilities — What Goes Where

| Layer | Responsible for | NOT responsible for |
|-------|----------------|---------------------|
| Controller | HTTP: routing, binding, returning views | Business logic, DB queries |
| Service | Business rules, validation, orchestration | HTTP context, View models |
| Repository | Data access, EF Core queries | Business logic |
| Model/Entity | Structure, data annotations | Behavior |

---

**Day 15 Preview:** Tomorrow you assemble everything into the complete Task Manager. The architecture is: Controller → ITaskService → ITaskRepository → AppDbContext. Each piece you've built this week slots in.
