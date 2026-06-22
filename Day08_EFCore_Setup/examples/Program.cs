// Day 08 — EF Core Setup: In-Memory Simulation
// This file simulates DbContext/DbSet behavior using in-memory collections.
//
// For the REAL EF Core experience, create an MVC project:
// dotnet new mvc -n Day08Demo
// dotnet add package Microsoft.EntityFrameworkCore.Sqlite
// dotnet add package Microsoft.EntityFrameworkCore.Design
// dotnet tool install --global dotnet-ef
// Then follow notes.md to create DbContext, appsettings.json, and run migrations.

// ── EXAMPLE 1 — Simulated DbContext & DbSet ──────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Simulated DbContext & DbSet ===\n");

var db = new FakeAppDbContext();

// SEED — same as HasData() in OnModelCreating
db.Categories.AddRange(
    new Category { Id = 1, Name = "Work" },
    new Category { Id = 2, Name = "Personal" },
    new Category { Id = 3, Name = "Shopping" }
);

db.Tasks.AddRange(
    new TaskItem { Id = 1, Title = "Set up EF Core",    CategoryId = 1, Priority = 3, IsCompleted = true },
    new TaskItem { Id = 2, Title = "Write migrations",  CategoryId = 1, Priority = 3 },
    new TaskItem { Id = 3, Title = "Buy groceries",     CategoryId = 3, Priority = 1 },
    new TaskItem { Id = 4, Title = "Read C# in Depth",  CategoryId = 2, Priority = 2, DueDate = DateTime.Today.AddDays(7) }
);

db.SaveChanges();

Console.WriteLine($"Tasks in DB: {db.Tasks.Count()}");
Console.WriteLine($"Categories in DB: {db.Categories.Count()}");

// ── EXAMPLE 2 — LINQ on DbSet (simulated) ────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: LINQ Queries on DbSet ===");

// In real EF Core: these become SQL queries
var workTasks = db.Tasks.Where(t => t.CategoryId == 1).ToList();
Console.WriteLine($"\nWork tasks: {workTasks.Count}");
foreach (var t in workTasks)
    Console.WriteLine($"  [{t.Id}] {t.Title} | Priority {t.Priority} | Done: {t.IsCompleted}");

// Ordering
var byPriority = db.Tasks.OrderByDescending(t => t.Priority).ThenBy(t => t.Title).ToList();
Console.WriteLine("\nAll tasks (by priority desc):");
foreach (var t in byPriority)
    Console.WriteLine($"  P{t.Priority}: {t.Title}");

// Count, Any
Console.WriteLine($"\nPending tasks: {db.Tasks.Count(t => !t.IsCompleted)}");
Console.WriteLine($"Has overdue: {db.Tasks.Any(t => t.DueDate < DateTime.Today && !t.IsCompleted)}");

// ── EXAMPLE 3 — Migration Workflow (documented) ────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Migration Workflow ===");

Console.WriteLine("Simulating migration workflow steps:");
Console.WriteLine();
Console.WriteLine("Step 1: After adding TaskItem model to DbContext:");
Console.WriteLine("  $ dotnet ef migrations add InitialCreate");
Console.WriteLine("  → Creates: Migrations/20250101000000_InitialCreate.cs");
Console.WriteLine();
Console.WriteLine("Step 2: Apply to database:");
Console.WriteLine("  $ dotnet ef database update");
Console.WriteLine("  → Runs SQL: CREATE TABLE Tasks (Id INTEGER PRIMARY KEY, Title TEXT, ...)");
Console.WriteLine("  → Runs SQL: CREATE TABLE Categories (...)");
Console.WriteLine("  → Inserts into __EFMigrationsHistory");
Console.WriteLine();
Console.WriteLine("Step 3: Add new property (e.g., Tags to TaskItem):");
Console.WriteLine("  $ dotnet ef migrations add AddTaskTags");
Console.WriteLine("  $ dotnet ef database update");
Console.WriteLine("  → Runs SQL: ALTER TABLE Tasks ADD Tags TEXT");
Console.WriteLine();
Console.WriteLine("Step 4: View generated SQL without applying:");
Console.WriteLine("  $ dotnet ef migrations script");

// ── EXAMPLE 4 — Connection String Formats ─────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Connection String Formats ===");

var connectionStrings = new Dictionary<string, string>
{
    ["SQLite (dev)"]       = "Data Source=taskmanager.db",
    ["SQLite (in-memory)"] = "Data Source=:memory:",
    ["SQL Server (local)"] = @"Server=(localdb)\mssqllocaldb;Database=TaskManager;Trusted_Connection=true",
    ["SQL Server (prod)"]  = "Server=prod-db.example.com;Database=TaskManager;User Id=app;Password=***",
    ["PostgreSQL"]         = "Host=localhost;Database=taskmanager;Username=postgres;Password=***",
};

foreach (var (name, cs) in connectionStrings)
    Console.WriteLine($"  [{name}]");
Console.WriteLine();
Console.WriteLine("In appsettings.json:");
Console.WriteLine(@"  {
    ""ConnectionStrings"": {
      ""Default"": ""Data Source=taskmanager.db""
    }
  }");

// ── EXAMPLE 5 — Simulated Seeding ────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Data Seeding Strategies ===");

Console.WriteLine("Strategy A: HasData() in OnModelCreating — runs with migrations");
Console.WriteLine(@"  modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = ""Work"" },
    new Category { Id = 2, Name = ""Personal"" }
  );");

Console.WriteLine();
Console.WriteLine("Strategy B: Seed on startup (dev only) — runs every time app starts");
Console.WriteLine(@"  if (!db.Categories.Any()) {
    db.Categories.AddRange( /* ... */ );
    db.SaveChanges();
  }");

Console.WriteLine("\n✓ Day 08 complete!");
Console.WriteLine("Now create a real MVC project and set up EF Core following notes.md");

// ── Simulated EF Core classes ─────────────────────────────────────────────────
class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
    public int Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int? CategoryId { get; set; }
}

class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

class FakeDbSet<T> where T : class
{
    private List<T> _data = new();
    public void Add(T item) => _data.Add(item);
    public void AddRange(IEnumerable<T> items) => _data.AddRange(items);
    public IQueryable<T> AsQueryable() => _data.AsQueryable();

    // Support LINQ directly
    public IEnumerable<T> Where(Func<T, bool> pred) => _data.Where(pred);
    public T? FirstOrDefault(Func<T, bool> pred) => _data.FirstOrDefault(pred);
    public int Count() => _data.Count;
    public int Count(Func<T, bool> pred) => _data.Count(pred);
    public bool Any(Func<T, bool> pred) => _data.Any(pred);
    public List<T> ToList() => new(_data);
    public IOrderedEnumerable<T> OrderByDescending<K>(Func<T, K> key) => _data.OrderByDescending(key);
}

class FakeAppDbContext
{
    public FakeDbSet<TaskItem> Tasks { get; } = new();
    public FakeDbSet<Category> Categories { get; } = new();
    public void SaveChanges() { /* in real EF Core, this writes to DB */ }
}
