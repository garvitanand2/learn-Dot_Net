// Day 14 — Dependency Injection: Full Console Demonstration

// ── EXAMPLE 1 — Basic DI Container Simulation ─────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: DI Container Simulation ===\n");

// Build a simple DI container
var container = new SimpleContainer();
container.Register<ILogger, ConsoleLogger>(Lifetime.Singleton);
container.Register<IEmailSender, SmtpEmailSender>(Lifetime.Transient);
container.Register<ITaskRepository, InMemoryTaskRepository>(Lifetime.Scoped);
container.Register<ITaskService, TaskService>(Lifetime.Scoped);

// Simulate request 1
Console.WriteLine("--- HTTP Request 1 ---");
using (var scope1 = container.CreateScope())
{
    var service1a = scope1.Resolve<ITaskService>();
    var service1b = scope1.Resolve<ITaskService>();
    Console.WriteLine($"Same instance within scope? {ReferenceEquals(service1a, service1b)}");
}

// Simulate request 2
Console.WriteLine("\n--- HTTP Request 2 ---");
using (var scope2 = container.CreateScope())
{
    var service2 = scope2.Resolve<ITaskService>();
    Console.WriteLine($"New scoped instance for new request: {service2.GetType().Name}");
}

// ── EXAMPLE 2 — Transient vs Scoped vs Singleton ──────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Lifetime Demonstration ===");

var singletonLogger = container.Resolve<ILogger>();
Console.WriteLine("\nSingleton (same every time):");
Console.WriteLine($"  Request 1: {container.Resolve<ILogger>().GetHashCode()}");
Console.WriteLine($"  Request 2: {container.Resolve<ILogger>().GetHashCode()}");
Console.WriteLine($"  Same? {ReferenceEquals(container.Resolve<ILogger>(), singletonLogger)}");

Console.WriteLine("\nTransient (new every time):");
var email1 = container.Resolve<IEmailSender>();
var email2 = container.Resolve<IEmailSender>();
Console.WriteLine($"  Instance 1 hash: {email1.GetHashCode()}");
Console.WriteLine($"  Instance 2 hash: {email2.GetHashCode()}");
Console.WriteLine($"  Same? {ReferenceEquals(email1, email2)}");

// ── EXAMPLE 3 — Service Layer Pattern ─────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Service Layer Pattern ===");

var repo = new InMemoryTaskRepository();
var logger = new ConsoleLogger();
var taskService = new TaskService(repo, logger);

// Create tasks via service
await taskService.CreateAsync(new CreateTaskDto("Set up project",  3, null), "user-1");
await taskService.CreateAsync(new CreateTaskDto("Write unit tests", 4, null), "user-1");
await taskService.CreateAsync(new CreateTaskDto("Buy groceries",   1, null), "user-2");

Console.WriteLine("\nAll tasks for user-1:");
var user1Tasks = await taskService.GetAllAsync("user-1");
foreach (var t in user1Tasks)
    Console.WriteLine($"  [{t.Id}] {t.Title} | P{t.Priority}");

Console.WriteLine("\nAll tasks for user-2:");
var user2Tasks = await taskService.GetAllAsync("user-2");
foreach (var t in user2Tasks)
    Console.WriteLine($"  [{t.Id}] {t.Title}");

// Update via service
await taskService.UpdateAsync(1, new UpdateTaskDto("Set up project - DONE", 3, true, null), "user-1");
var updated = (await taskService.GetAllAsync("user-1")).First(t => t.Id == 1);
Console.WriteLine($"\nAfter update: {updated.Title} | Done: {updated.IsCompleted}");

// Stats
var stats = await taskService.GetStatsAsync("user-1");
Console.WriteLine($"\nStats for user-1: {stats.Total} total, {stats.Completed} done, {stats.Overdue} overdue");

// ── EXAMPLE 4 — Repository Pattern ────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Repository Pattern ===");

var genericRepo = new InMemoryGenericRepository<TaskModel>();
await genericRepo.AddAsync(new TaskModel(0, "Task A", false));
await genericRepo.AddAsync(new TaskModel(0, "Task B", true));
await genericRepo.AddAsync(new TaskModel(0, "Task C", false));
await genericRepo.SaveChangesAsync();

var allItems = await genericRepo.GetAllAsync();
Console.WriteLine($"All items: {string.Join(", ", allItems.Select(t => t.Title))}");

var item1 = await genericRepo.GetByIdAsync(1);
Console.WriteLine($"GetById(1): {item1?.Title ?? "not found"}");

await genericRepo.DeleteAsync(2);
await genericRepo.SaveChangesAsync();
Console.WriteLine($"After delete(2): {string.Join(", ", (await genericRepo.GetAllAsync()).Select(t => t.Title))}");

Console.WriteLine("\n✓ Day 14 complete!");

// ── Interfaces ────────────────────────────────────────────────────────────────
interface ILogger { void Log(string msg); }
interface IEmailSender { void Send(string to, string subject, string body); }
interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll(string userId);
    TaskItem? GetById(int id);
    TaskItem Add(TaskItem task);
    void Update(TaskItem task);
}
interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1);
    Task<TaskItem> CreateAsync(CreateTaskDto dto, string userId);
    Task UpdateAsync(int id, UpdateTaskDto dto, string userId);
    Task<TaskStats> GetStatsAsync(string userId);
}
interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task DeleteAsync(int id);
    Task SaveChangesAsync();
}

// ── Implementations ───────────────────────────────────────────────────────────
class ConsoleLogger : ILogger
{
    private static readonly ConsoleLogger _instance = new();
    public static ConsoleLogger Instance => _instance;
    public void Log(string msg) => Console.WriteLine($"  [LOG] {msg}");
}

class SmtpEmailSender : IEmailSender
{
    public void Send(string to, string subject, string body)
        => Console.WriteLine($"  [EMAIL] To:{to} | {subject}");
}

class TaskItem { public int Id { get; set; } public string Title { get; set; } = ""; public bool IsCompleted { get; set; } public int Priority { get; set; } public DateTime? DueDate { get; set; } public string UserId { get; set; } = ""; public bool IsDeleted { get; set; } }
record CreateTaskDto(string Title, int Priority, DateTime? DueDate);
record UpdateTaskDto(string Title, int Priority, bool IsCompleted, DateTime? DueDate);
record TaskStats(int Total, int Completed, int Overdue);

class InMemoryTaskRepository : ITaskRepository
{
    private List<TaskItem> _data = new();
    private int _nextId = 1;
    public IEnumerable<TaskItem> GetAll(string userId) => _data.Where(t => t.UserId == userId && !t.IsDeleted);
    public TaskItem? GetById(int id) => _data.FirstOrDefault(t => t.Id == id);
    public TaskItem Add(TaskItem t) { t.Id = _nextId++; _data.Add(t); return t; }
    public void Update(TaskItem t) { var idx = _data.FindIndex(x => x.Id == t.Id); if (idx >= 0) _data[idx] = t; }
}

class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;
    private readonly ILogger _logger;
    public TaskService(ITaskRepository repo, ILogger logger) { _repo = repo; _logger = logger; }
    public async Task<IEnumerable<TaskItem>> GetAllAsync(string userId, string? status = null, int page = 1) =>
        await Task.FromResult(_repo.GetAll(userId).ToList());
    public async Task<TaskItem> CreateAsync(CreateTaskDto dto, string userId)
    {
        var t = _repo.Add(new TaskItem { Title = dto.Title, Priority = dto.Priority, DueDate = dto.DueDate, UserId = userId });
        _logger.Log($"Created task [{t.Id}] '{t.Title}' for {userId}");
        return await Task.FromResult(t);
    }
    public async Task UpdateAsync(int id, UpdateTaskDto dto, string userId)
    {
        var t = _repo.GetById(id) ?? throw new KeyNotFoundException();
        t.Title = dto.Title; t.Priority = dto.Priority; t.IsCompleted = dto.IsCompleted; t.DueDate = dto.DueDate;
        _repo.Update(t);
        await Task.CompletedTask;
    }
    public async Task<TaskStats> GetStatsAsync(string userId)
    {
        var tasks = _repo.GetAll(userId).ToList();
        return await Task.FromResult(new TaskStats(tasks.Count, tasks.Count(t => t.IsCompleted), tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today)));
    }
}

class TaskModel { public int Id { get; set; } public string Title { get; set; } = ""; public bool Done { get; set; } public TaskModel(int id, string t, bool d) { Id = id; Title = t; Done = d; } }

class InMemoryGenericRepository<T> : IRepository<T> where T : class
{
    private List<T> _data = new();
    private int _nextId = 1;
    private System.Reflection.PropertyInfo? IdProp => typeof(T).GetProperty("Id");

    public async Task<T?> GetByIdAsync(int id) => await Task.FromResult(_data.FirstOrDefault(x => (int)(IdProp?.GetValue(x) ?? 0) == id));
    public async Task<IEnumerable<T>> GetAllAsync() => await Task.FromResult(_data.ToList());
    public async Task AddAsync(T entity) { IdProp?.SetValue(entity, _nextId++); _data.Add(entity); await Task.CompletedTask; }
    public async Task DeleteAsync(int id) { var e = await GetByIdAsync(id); if (e != null) _data.Remove(e); }
    public async Task SaveChangesAsync() { await Task.CompletedTask; Console.WriteLine("  [DB] Changes saved"); }
}

// ── Simple DI Container ────────────────────────────────────────────────────────
enum Lifetime { Transient, Scoped, Singleton }

class SimpleContainer
{
    private record Registration(Type Interface, Func<SimpleContainer, object> Factory, Lifetime Lifetime);
    private List<Registration> _registrations = new();
    private Dictionary<Type, object> _singletons = new();

    public void Register<TInterface, TImpl>(Lifetime lifetime)
        where TInterface : class
        where TImpl : class, TInterface, new()
    {
        _registrations.Add(new Registration(typeof(TInterface), _ => new TImpl(), lifetime));
    }

    public TInterface Resolve<TInterface>() where TInterface : class
    {
        var reg = _registrations.FirstOrDefault(r => r.Interface == typeof(TInterface));
        if (reg == null) throw new InvalidOperationException($"{typeof(TInterface).Name} not registered");
        if (reg.Lifetime == Lifetime.Singleton)
        {
            if (!_singletons.ContainsKey(reg.Interface)) _singletons[reg.Interface] = reg.Factory(this);
            return (TInterface)_singletons[reg.Interface];
        }
        return (TInterface)reg.Factory(this);
    }

    public IDisposable CreateScope() => new FakeScope(this);
}

class FakeScope : IDisposable
{
    private readonly SimpleContainer _parent;
    private readonly Dictionary<Type, object> _scopeInstances = new();
    public FakeScope(SimpleContainer parent) => _parent = parent;
    public TInterface Resolve<TInterface>() where TInterface : class => _parent.Resolve<TInterface>();
    public void Dispose() { }
}
