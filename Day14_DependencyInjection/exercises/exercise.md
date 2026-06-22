# Day 14 Exercises — Dependency Injection & Services

---

## Exercise 1 — Register and Use a Service

**Task:** Refactor the `TasksController` to use a service layer:
1. Create `Services/ITaskService.cs` with these methods:
   - `Task<IEnumerable<TaskItem>> GetAllAsync(string userId)`
   - `Task<TaskItem?> GetByIdAsync(int id, string userId)`
   - `Task<TaskItem> CreateAsync(CreateTaskViewModel vm, string userId)`
   - `Task UpdateAsync(int id, EditTaskViewModel vm, string userId)`
   - `Task DeleteAsync(int id, string userId)`
2. Create `Services/TaskService.cs` implementing `ITaskService` (inject `AppDbContext`)
3. Register in `Program.cs`: `builder.Services.AddScoped<ITaskService, TaskService>()`
4. Update `TasksController` to inject `ITaskService` instead of `AppDbContext`

**Expected result:** App works exactly the same, but the controller has zero direct DB calls.

**Hint:**
```csharp
// Get current user ID in controller actions
private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
```

---

## Exercise 2 — Logging Service

**Task:** Add structured logging to `TaskService`:
1. Inject `ILogger<TaskService>` via constructor
2. Log `Information` when a task is created: `"Task {Id} created by user {UserId}"`
3. Log `Warning` when a task is not found (GetById returns null)
4. Log `Error` (inside a try-catch) if `SaveChangesAsync` fails

Run the app, create a task, and verify the log appears in the console terminal.

**Expected result in terminal:**
```
info: TaskManager.Services.TaskService[0]
      Task 3 created by user a1b2c3d4...
```

**Hint:** ASP.NET Core logs to console by default in Development mode. No extra packages needed.

---

## Exercise 3 — Email Notification Service

**Task:** Add an email service that gets called when a task is created:
1. Create interface:
   ```csharp
   public interface IEmailService
   {
       Task SendTaskCreatedAsync(string userEmail, string taskTitle);
   }
   ```
2. Create `Services/ConsoleEmailService.cs` that prints to console (no real SMTP yet):
   ```csharp
   Console.WriteLine($"[EMAIL] Task '{taskTitle}' created — sent to {userEmail}");
   ```
3. Register as `Transient` (a new instance per call is fine for stateless email sending)
4. Inject `IEmailService` into `TaskService` and call it in `CreateAsync`

**Expected result:** When a task is created, console shows `[EMAIL]` message.

**Bonus:** How would you swap this to a real SMTP sender without changing `TaskService` at all?

---

## Exercise 4 — Scoped vs Singleton — Spot the Bug

**Task:** Identify and fix the bug in this code:

```csharp
// Program.cs
builder.Services.AddSingleton<IStatisticsService, StatisticsService>();

// Services/StatisticsService.cs
public class StatisticsService : IStatisticsService
{
    private readonly AppDbContext _db;
    public StatisticsService(AppDbContext db) => _db = db;

    public async Task<int> GetTotalTaskCountAsync()
        => await _db.Tasks.CountAsync();
}
```

Questions:
1. Why will this cause a runtime exception?
2. What lifetime should `StatisticsService` use? Why?
3. What if it genuinely needed to be `Singleton` — how would you work around it?

**Expected answer:** Write a comment block explaining the Captive Dependency problem and the fix.

**Hint:** A `Singleton` service lives forever. A `Scoped` service (like `AppDbContext`) is destroyed after each request. A Singleton cannot hold a reference to a Scoped service.

---

## Exercise 5 — Generic Repository

**Task:** Create and use a generic repository:
1. Create `Repositories/IRepository.cs` with interface from `notes.md`
2. Create `Repositories/EfRepository.cs` implementing it using `AppDbContext`
3. Create `Repositories/ITaskRepository.cs` extending `IRepository<TaskItem>` with:
   - `Task<IEnumerable<TaskItem>> GetByUserAsync(string userId, bool includeCategory = true)`
4. Create `Repositories/TaskRepository.cs` implementing it (inherits `EfRepository<TaskItem>`)
5. Register both in `Program.cs`:
   ```csharp
   builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
   builder.Services.AddScoped<ITaskRepository, TaskRepository>();
   ```
6. Inject `ITaskRepository` into `TaskService` instead of using `AppDbContext` directly

**Expected result:** Full chain: `Controller → ITaskService → ITaskRepository → AppDbContext`. Each layer tested independently.
