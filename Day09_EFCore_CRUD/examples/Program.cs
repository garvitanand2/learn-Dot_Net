// Day 09 — EF Core CRUD: In-Memory Simulation with Async Patterns
// This simulates EF Core operations. For real EF Core, use an MVC project with SQLite.

// ── EXAMPLE 1 — Async/Await Pattern ──────────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Async/Await Patterns ===\n");

var db = new FakeDbContext();
await db.SeedAsync();

// Simulate ToListAsync
Console.WriteLine("All tasks (simulated async):");
var allTasks = await db.Tasks.ToListAsync();
foreach (var t in allTasks)
    Console.WriteLine($"  [{t.Id}] {t.Title} | P{t.Priority} | {(t.IsCompleted ? "Done" : "Pending")}");

// Simulate FindAsync
Console.WriteLine("\nFindAsync(2):");
var found = await db.Tasks.FindAsync(2);
Console.WriteLine($"  → {found?.Title ?? "Not found"}");

// Simulate AnyAsync / CountAsync
bool hasOverdue = await db.Tasks.AnyAsync(t => !t.IsCompleted && t.DueDate < DateTime.Today);
int pendingCount = await db.Tasks.CountAsync(t => !t.IsCompleted);
Console.WriteLine($"\nHas overdue: {hasOverdue} | Pending count: {pendingCount}");

// ── EXAMPLE 2 — CREATE ────────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: CREATE ===");

var newTask = new TaskItem
{
    Title = "Learn async/await",
    Priority = 3,
    CategoryId = 1,
    CreatedAt = DateTime.UtcNow
};

await db.Tasks.AddAsync(newTask);
await db.SaveChangesAsync();
Console.WriteLine($"Created task with Id: {newTask.Id}");  // Id auto-assigned

// AddRange
var moreTasks = new[]
{
    new TaskItem { Title = "Write integration tests", Priority = 4, CategoryId = 1 },
    new TaskItem { Title = "Update README",           Priority = 1, CategoryId = 2 }
};
await db.Tasks.AddRangeAsync(moreTasks);
await db.SaveChangesAsync();
Console.WriteLine($"Total tasks after bulk add: {await db.Tasks.CountAsync()}");

// ── EXAMPLE 3 — READ with Filtering ──────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: READ with Filters ===");

// Where + OrderBy + Take
var topPending = await db.Tasks
    .WhereAsync(t => !t.IsCompleted)
    .OrderByDescendingAsync(t => t.Priority)
    .TakeAsync(3);

Console.WriteLine("Top 3 pending by priority:");
foreach (var t in topPending)
    Console.WriteLine($"  P{t.Priority}: {t.Title}");

// Pagination simulation
int page = 1, pageSize = 3;
var paged = await db.Tasks
    .SkipAsync((page - 1) * pageSize)
    .TakeAsync(pageSize);
Console.WriteLine($"\nPage {page} (size {pageSize}):");
foreach (var t in paged) Console.WriteLine($"  {t.Title}");

// ── EXAMPLE 4 — UPDATE ────────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: UPDATE ===");

// Option A: Load → Modify → Save (recommended)
var taskToUpdate = await db.Tasks.FindAsync(1);
if (taskToUpdate != null)
{
    Console.WriteLine($"Before: {taskToUpdate.Title} | Done: {taskToUpdate.IsCompleted}");
    taskToUpdate.IsCompleted = true;
    taskToUpdate.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    var afterUpdate = await db.Tasks.FindAsync(1);
    Console.WriteLine($"After:  {afterUpdate?.Title} | Done: {afterUpdate?.IsCompleted}");
}

// ── EXAMPLE 5 — DELETE ────────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: DELETE ===");

int beforeCount = await db.Tasks.CountAsync();
var taskToDelete = await db.Tasks.FindAsync(3);
if (taskToDelete != null)
{
    db.Tasks.Remove(taskToDelete);
    await db.SaveChangesAsync();
}
int afterCount = await db.Tasks.CountAsync();
Console.WriteLine($"Tasks before delete: {beforeCount}, after: {afterCount}");

// Soft delete simulation
var taskToSoftDelete = await db.Tasks.FindAsync(2);
if (taskToSoftDelete != null)
{
    taskToSoftDelete.IsDeleted = true;
    taskToSoftDelete.DeletedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();
    Console.WriteLine($"Soft deleted: {taskToSoftDelete.Title}");
}

// Query excluding soft-deleted
var activeTasks = await db.Tasks.WhereAsync(t => !t.IsDeleted);
Console.WriteLine($"Active tasks (excl. soft-deleted): {activeTasks.Count}");

// ── EXAMPLE 6 — Include (Related Data) ────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 6: Include Related Data ===");

// Without Include — category is null
var tasksNoInclude = await db.Tasks.ToListAsync();
Console.WriteLine($"Without Include: Task[0].Category = {tasksNoInclude.FirstOrDefault()?.Category?.Name ?? "null"}");

// With Include — category is loaded
var tasksWithInclude = await db.Tasks.IncludeCategory(db.Categories);
Console.WriteLine("With Include:");
foreach (var t in tasksWithInclude)
    Console.WriteLine($"  {t.Title} → Category: {t.Category?.Name ?? "None"}");

Console.WriteLine("\n✓ Day 09 complete!");
Console.WriteLine("Apply this to a real MVC project with EF Core + SQLite.");

// ── Fake EF Core classes ──────────────────────────────────────────────────────
class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}

class Category { public int Id { get; set; } public string Name { get; set; } = ""; }

// Simulated async DbSet
class FakeDbSet
{
    private List<TaskItem> _data = new();
    private int _nextId = 1;

    public async Task AddAsync(TaskItem item) { item.Id = _nextId++; _data.Add(item); await Task.CompletedTask; }
    public async Task AddRangeAsync(IEnumerable<TaskItem> items) { foreach (var i in items) await AddAsync(i); }
    public void Remove(TaskItem item) => _data.Remove(item);
    public async Task<List<TaskItem>> ToListAsync() => await Task.FromResult(new List<TaskItem>(_data));
    public async Task<TaskItem?> FindAsync(int id) => await Task.FromResult(_data.FirstOrDefault(t => t.Id == id));
    public async Task<bool> AnyAsync(Func<TaskItem, bool> pred) => await Task.FromResult(_data.Any(pred));
    public async Task<int> CountAsync(Func<TaskItem, bool>? pred = null) => await Task.FromResult(pred == null ? _data.Count : _data.Count(pred));
    public FakeDbSetQuery WhereAsync(Func<TaskItem, bool> pred) => new FakeDbSetQuery(_data.Where(pred).ToList());
    public FakeDbSetQuery SkipAsync(int n) => new FakeDbSetQuery(_data.Skip(n).ToList());
    public FakeDbSetQuery TakeAsync(int n) => new FakeDbSetQuery(_data.Take(n).ToList());
    public async Task<List<TaskItem>> IncludeCategory(FakeCategorySet cats)
    {
        var result = new List<TaskItem>(_data);
        var catLookup = (await cats.ToListAsync()).ToDictionary(c => c.Id);
        foreach (var t in result) t.Category = t.CategoryId.HasValue && catLookup.TryGetValue(t.CategoryId.Value, out var c) ? c : null;
        return result;
    }
}

class FakeDbSetQuery
{
    private List<TaskItem> _data;
    public FakeDbSetQuery(List<TaskItem> data) { _data = data; }
    public FakeDbSetQuery OrderByDescendingAsync(Func<TaskItem, int> key) => new FakeDbSetQuery(_data.OrderByDescending(key).ToList());
    public async Task<List<TaskItem>> TakeAsync(int n) => await Task.FromResult(_data.Take(n).ToList());
    public int Count => _data.Count;
    public System.Collections.IEnumerator GetEnumerator() => _data.GetEnumerator();
}

class FakeCategorySet
{
    private List<Category> _data = new() {
        new Category { Id = 1, Name = "Work" },
        new Category { Id = 2, Name = "Personal" },
        new Category { Id = 3, Name = "Shopping" }
    };
    public async Task<List<Category>> ToListAsync() => await Task.FromResult(new List<Category>(_data));
}

class FakeDbContext
{
    public FakeDbSet Tasks { get; } = new();
    public FakeCategorySet Categories { get; } = new();

    public async Task SaveChangesAsync() => await Task.CompletedTask;

    public async Task SeedAsync()
    {
        await Tasks.AddRangeAsync(new[]
        {
            new TaskItem { Title = "Set up project",   Priority = 3, CategoryId = 1, IsCompleted = true },
            new TaskItem { Title = "Write migrations",  Priority = 3, CategoryId = 1 },
            new TaskItem { Title = "Buy groceries",     Priority = 1, CategoryId = 3, DueDate = DateTime.Today.AddDays(-1) },
            new TaskItem { Title = "Read C# in Depth",  Priority = 2, CategoryId = 2, DueDate = DateTime.Today.AddDays(7) },
        });
    }
}
