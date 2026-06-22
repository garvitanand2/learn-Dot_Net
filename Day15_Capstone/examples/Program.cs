// Day 15 — Capstone: Complete Task Manager Simulation
// This file demonstrates the full application flow in a console app.
// The real application is an ASP.NET MVC web project — see notes.md for the full source.

using System.Text.Json;
using System.ComponentModel.DataAnnotations;

Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║   Task Manager — Full App Simulation  ║");
Console.WriteLine("╚══════════════════════════════════════╝\n");

// ── EXAMPLE 1 — Full Registration + Login Flow ────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Authentication Flow ===\n");

var userStore = new InMemoryUserStore();
var authService = new AuthService(userStore);

// Register
var regResult = await authService.RegisterAsync(
    new RegisterDto("alice@example.com", "Alice Smith", "P@ssword1!"));
Console.WriteLine($"Register: {(regResult.Success ? "OK" : regResult.Error)}");

// Duplicate email
var dupResult = await authService.RegisterAsync(
    new RegisterDto("alice@example.com", "Other", "P@ssword1!"));
Console.WriteLine($"Duplicate register: {dupResult.Error}");

// Login
var loginResult = await authService.LoginAsync("alice@example.com", "P@ssword1!");
Console.WriteLine($"Login: {(loginResult.Success ? $"Welcome, {loginResult.UserId![:8]}..." : loginResult.Error)}");

// Wrong password
var badLogin = await authService.LoginAsync("alice@example.com", "wrong");
Console.WriteLine($"Bad login: {badLogin.Error}");

// ── EXAMPLE 2 — Full CRUD Task Flow ──────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Task CRUD ===\n");

var userId = loginResult.UserId!;
var categoryRepo = new InMemoryCategoryRepo();
var taskRepo = new InMemoryTaskRepo();
var taskService = new TaskService(taskRepo, categoryRepo);

// Seed categories
categoryRepo.Add(new Category(1, "Work", "#0d6efd", userId));
categoryRepo.Add(new Category(2, "Personal", "#198754", userId));

// Create tasks
var t1 = await taskService.CreateAsync(new CreateTaskDto("Set up CI/CD pipeline", "Configure GitHub Actions", 4, DateTime.Today.AddDays(3), 1), userId);
var t2 = await taskService.CreateAsync(new CreateTaskDto("Write unit tests", "Cover service layer", 3, DateTime.Today.AddDays(7), 1), userId);
var t3 = await taskService.CreateAsync(new CreateTaskDto("Buy birthday gift", null, 2, DateTime.Today.AddDays(-1), 2), userId);
var t4 = await taskService.CreateAsync(new CreateTaskDto("Read Clean Code book", null, 1, null, 2), userId);

Console.WriteLine("All tasks:");
foreach (var t in await taskService.GetAllAsync(userId))
    Console.WriteLine($"  [{t.Id}] P{t.Priority} {t.Title,-30} Due: {t.DueDate?.ToString("MMM dd") ?? "none",-8} Cat: {t.CategoryName}");

// Filter by status
Console.WriteLine("\nPending tasks:");
foreach (var t in await taskService.GetAllAsync(userId, "pending"))
    Console.WriteLine($"  {t.Title}");

// Update — mark complete
await taskService.ToggleCompleteAsync(t1.Id, userId);
Console.WriteLine($"\nToggled '{t1.Title}' → IsCompleted: {(await taskService.GetByIdAsync(t1.Id, userId))?.IsCompleted}");

// Stats
var stats = await taskService.GetStatsAsync(userId);
Console.WriteLine($"\nDashboard Stats:");
Console.WriteLine($"  Total:    {stats.Total}");
Console.WriteLine($"  Complete: {stats.Completed}");
Console.WriteLine($"  Pending:  {stats.Pending}");
Console.WriteLine($"  Overdue:  {stats.Overdue}");
Console.WriteLine($"  Rate:     {stats.CompletionRate:F1}%");

// Delete (soft)
await taskService.DeleteAsync(t4.Id, userId);
var afterDelete = await taskService.GetAllAsync(userId);
Console.WriteLine($"\nAfter delete — task count: {afterDelete.Count()}");

// ── EXAMPLE 3 — Validation Simulation ────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: ViewModel Validation ===\n");

var validVm = new CreateTaskDto("Valid task", null, 3, null, null);
ValidateAndPrint(validVm, "Valid task");

var invalidVm = new CreateTaskDto("", null, 10, null, null);  // empty title, priority out of range
ValidateAndPrint(invalidVm, "Empty title + bad priority");

// ── EXAMPLE 4 — REST API Response Simulation ─────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: REST API Response ===\n");

var allTasks = await taskService.GetAllAsync(userId);
var apiResponse = allTasks.Select(t => new TaskApiDto(
    t.Id, t.Title, t.IsCompleted, t.Priority,
    t.DueDate?.ToString("yyyy-MM-dd"),
    t.CategoryName,
    GetPriorityLabel(t.Priority)
));

Console.WriteLine("GET /api/tasks response:");
Console.WriteLine(JsonSerializer.Serialize(apiResponse, new JsonSerializerOptions { WriteIndented = true }));

// ── EXAMPLE 5 — Category Stats (ViewComponent simulation) ────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Category Stats ViewComponent ===\n");

var tasks = await taskService.GetAllAsync(userId);
var categoryStats = tasks
    .GroupBy(t => t.CategoryName ?? "Uncategorized")
    .Select(g => new { Category = g.Key, Total = g.Count(), Done = g.Count(t => t.IsCompleted) })
    .OrderByDescending(x => x.Total);

Console.WriteLine("TaskStats ViewComponent output:");
foreach (var cs in categoryStats)
    Console.WriteLine($"  {cs.Category,-15} {cs.Done}/{cs.Total} done");

Console.WriteLine("\n✓ Capstone simulation complete — 15 days done!");

// ── Helpers ──────────────────────────────────────────────────────────────────
static string GetPriorityLabel(int p) => p switch {
    1 => "Very Low", 2 => "Low", 3 => "Medium", 4 => "High", 5 => "Critical", _ => "Unknown"
};

static void ValidateAndPrint(CreateTaskDto dto, string label)
{
    var ctx = new ValidationContext(dto);
    var results = new List<ValidationResult>();
    bool valid = Validator.TryValidateObject(dto, ctx, results, true);
    Console.WriteLine($"  {label}: {(valid ? "Valid ✓" : "Invalid ✗")}");
    foreach (var r in results)
        Console.WriteLine($"    → {r.ErrorMessage}");
}

// ── Domain Records ────────────────────────────────────────────────────────────
record Category(int Id, string Name, string Color, string UserId);
record CreateTaskDto(
    [Required, StringLength(200)] string Title,
    string? Description,
    [Range(1, 5)] int Priority,
    DateTime? DueDate,
    int? CategoryId);
record RegisterDto(string Email, string DisplayName, string Password);
record TaskDto(int Id, string Title, bool IsCompleted, int Priority, DateTime? DueDate, string? CategoryName);
record TaskApiDto(int Id, string Title, bool IsCompleted, int Priority, string? DueDate, string? Category, string PriorityLabel);
record TaskStats(int Total, int Completed, int Pending, int Overdue) {
    public double CompletionRate => Total > 0 ? Completed * 100.0 / Total : 0;
}
record AuthResult(bool Success, string? UserId = null, string? Error = null);

// ── Models ────────────────────────────────────────────────────────────────────
class TaskModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int Priority { get; set; } = 3;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string UserId { get; set; } = "";
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

class UserModel
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int FailedLoginAttempts { get; set; }
    public bool IsLockedOut { get; set; }
}

// ── Repositories ─────────────────────────────────────────────────────────────
class InMemoryTaskRepo
{
    private List<TaskModel> _data = new();
    private int _nextId = 1;
    public TaskModel Add(TaskModel t) { t.Id = _nextId++; _data.Add(t); return t; }
    public void Update(TaskModel t) { var i = _data.FindIndex(x => x.Id == t.Id); if (i >= 0) _data[i] = t; }
    public TaskModel? GetById(int id) => _data.FirstOrDefault(t => t.Id == id && !t.IsDeleted);
    public IEnumerable<TaskModel> GetByUser(string userId) => _data.Where(t => t.UserId == userId && !t.IsDeleted);
}

class InMemoryCategoryRepo
{
    private List<Category> _data = new();
    public void Add(Category c) => _data.Add(c);
    public Category? GetById(int id) => _data.FirstOrDefault(c => c.Id == id);
    public IEnumerable<Category> GetByUser(string userId) => _data.Where(c => c.UserId == userId);
}

class InMemoryUserStore
{
    private List<UserModel> _users = new();
    public UserModel? FindByEmail(string email) => _users.FirstOrDefault(u => u.Email == email);
    public void Add(UserModel u) => _users.Add(u);
}

// ── Services ─────────────────────────────────────────────────────────────────
class AuthService
{
    private readonly InMemoryUserStore _store;
    public AuthService(InMemoryUserStore store) => _store = store;

    public async Task<AuthResult> RegisterAsync(RegisterDto dto)
    {
        await Task.Delay(1);
        if (_store.FindByEmail(dto.Email) != null)
            return new AuthResult(false, Error: $"Email '{dto.Email}' is already taken");
        if (dto.Password.Length < 8)
            return new AuthResult(false, Error: "Password must be at least 8 characters");

        var user = new UserModel {
            Email = dto.Email,
            DisplayName = dto.DisplayName,
            PasswordHash = BCryptSimple(dto.Password)
        };
        _store.Add(user);
        return new AuthResult(true, user.Id);
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        await Task.Delay(1);
        var user = _store.FindByEmail(email);
        if (user == null) return new AuthResult(false, Error: "Invalid email or password");
        if (user.IsLockedOut) return new AuthResult(false, Error: "Account locked due to too many failed attempts");
        if (BCryptSimple(password) != user.PasswordHash)
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= 5) user.IsLockedOut = true;
            return new AuthResult(false, Error: "Invalid email or password");
        }
        user.FailedLoginAttempts = 0;
        return new AuthResult(true, user.Id);
    }

    private static string BCryptSimple(string s) => Convert.ToBase64String(
        System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(s + "SALT")));
}

class TaskService
{
    private readonly InMemoryTaskRepo _repo;
    private readonly InMemoryCategoryRepo _catRepo;
    public TaskService(InMemoryTaskRepo repo, InMemoryCategoryRepo catRepo) { _repo = repo; _catRepo = catRepo; }

    public async Task<TaskDto> CreateAsync(CreateTaskDto dto, string userId)
    {
        var cat = dto.CategoryId.HasValue ? _catRepo.GetById(dto.CategoryId.Value) : null;
        var t = _repo.Add(new TaskModel {
            Title = dto.Title, Description = dto.Description, Priority = dto.Priority,
            DueDate = dto.DueDate, CategoryId = dto.CategoryId, CategoryName = cat?.Name, UserId = userId
        });
        return await Task.FromResult(ToDto(t));
    }

    public async Task<IEnumerable<TaskDto>> GetAllAsync(string userId, string? status = null)
    {
        var tasks = _repo.GetByUser(userId);
        if (status == "pending")   tasks = tasks.Where(t => !t.IsCompleted);
        if (status == "completed") tasks = tasks.Where(t => t.IsCompleted);
        return await Task.FromResult(tasks.Select(ToDto).ToList());
    }

    public async Task<TaskDto?> GetByIdAsync(int id, string userId)
    {
        var t = _repo.GetById(id);
        if (t == null || t.UserId != userId) return null;
        return await Task.FromResult(ToDto(t));
    }

    public async Task ToggleCompleteAsync(int id, string userId)
    {
        var t = _repo.GetById(id);
        if (t != null && t.UserId == userId) { t.IsCompleted = !t.IsCompleted; _repo.Update(t); }
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var t = _repo.GetById(id);
        if (t != null && t.UserId == userId) { t.IsDeleted = true; _repo.Update(t); }
        await Task.CompletedTask;
    }

    public async Task<TaskStats> GetStatsAsync(string userId)
    {
        var all = _repo.GetByUser(userId).ToList();
        return await Task.FromResult(new TaskStats(
            all.Count,
            all.Count(t => t.IsCompleted),
            all.Count(t => !t.IsCompleted),
            all.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today)
        ));
    }

    private static TaskDto ToDto(TaskModel t) =>
        new(t.Id, t.Title, t.IsCompleted, t.Priority, t.DueDate, t.CategoryName);
}
