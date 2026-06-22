# Day 02 — Real-World Context: OOP in ASP.NET MVC

## MVC Models ARE Classes

Every row in your database becomes an object. In a Task Manager app:

```csharp
// Models/TaskItem.cs — this is your Day 02 class knowledge applied directly
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }

    // Navigation property — related entity (EF Core loads this)
    public ApplicationUser? AssignedTo { get; set; }
    public string? AssignedToId { get; set; }

    // Computed — not stored in DB
    public bool IsOverdue => !IsCompleted && DueDate < DateTime.UtcNow;
}

public enum Priority { Low, Medium, High, Critical }
```

---

## Interfaces Power the Controller

In Day 14 you'll learn Dependency Injection. The pattern relies entirely on interfaces:

```csharp
// Services/ITaskService.cs
public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(string userId);
    Task<TaskItem?> GetByIdAsync(int id);
    Task CreateAsync(TaskItem task, string userId);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
}

// Controllers/TasksController.cs
public class TasksController : Controller
{
    private readonly ITaskService _taskService;  // depends on interface, not concrete class

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;  // injected by DI container
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var tasks = await _taskService.GetAllAsync(userId);
        return View(tasks);
    }
}
```

Why interfaces? You can swap `SqlTaskService` for `InMemoryTaskService` in tests without changing the controller. The controller doesn't care *how* tasks are stored.

---

## Inheritance in ASP.NET Core Identity

ASP.NET Core Identity uses inheritance extensively. You can extend the built-in user:

```csharp
// Extending IdentityUser (which is a class, just like Animal/Dog in today's lesson)
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}

// IdentityUser has: Id, Email, UserName, PasswordHash, etc.
// Your ApplicationUser inherits ALL of those + adds FullName, AvatarUrl
```

---

## Static Helper Classes — Real Usage

```csharp
// Helpers/DateHelper.cs — static utility class used across controllers and views
public static class DateHelper
{
    public static string Relative(DateTime date)
    {
        var diff = DateTime.UtcNow - date;
        return diff.TotalMinutes < 1  ? "just now"
             : diff.TotalHours < 1   ? $"{(int)diff.TotalMinutes}m ago"
             : diff.TotalDays < 1    ? $"{(int)diff.TotalHours}h ago"
             : diff.TotalDays < 7    ? $"{(int)diff.TotalDays}d ago"
             : date.ToString("MMM dd, yyyy");
    }
}

// Used in a Razor view:
// <span>Created @DateHelper.Relative(task.CreatedAt)</span>
```

---

## Why These Patterns Matter in Production

**E-commerce (Shopify-like):** `Product` is a base class. `PhysicalProduct`, `DigitalProduct`, `SubscriptionProduct` inherit from it. Each overrides `CalculateFulfillment()` differently — same interface, different behavior. Controllers call `product.CalculateFulfillment()` without caring which type.

**Banking portal:** `BankAccount` interface with `SavingsAccount`, `CheckingAccount`, `BusinessAccount` implementations. The transfer service takes `IBankAccount` parameters — it can transfer between any account types without knowing their specifics.

**Task Manager (this course):** Your `TaskItem` model. Day 07 adds Data Annotations. Day 09 persists it to a database. Day 11 links it to a user. Every day builds on this class.

---

## Connecting to Future Days

- **Day 07:** Data Annotations (`[Required]`, `[StringLength]`) decorate model class properties
- **Day 08:** DbContext has `DbSet<TaskItem>` — EF Core maps your class to a database table
- **Day 11:** `ApplicationUser : IdentityUser` — inheritance with ASP.NET Core Identity
- **Day 14:** Interfaces (`ITaskService`) enable the Dependency Injection pattern

Today's OOP is the structural backbone of every future day.
