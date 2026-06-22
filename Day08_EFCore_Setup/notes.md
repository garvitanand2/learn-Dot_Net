# Day 08 — Entity Framework Core Setup

**Time estimate:** 60–75 minutes  
**Daily goal:** Connect your MVC app to a real database using EF Core, write your first migration, and understand the code-first workflow.

---

## What is an ORM?

ORM (Object-Relational Mapper) translates between your C# classes and database tables. Instead of writing SQL, you write C# — EF Core generates the SQL for you.

> **Analogy:** An ORM is like Google Translate for databases. You speak C# (`tasks.Where(t => t.IsCompleted)`), EF Core translates to SQL (`SELECT * FROM Tasks WHERE IsCompleted = 1`), executes it on the database, and translates results back to C# objects.

| Without ORM | With EF Core |
|-------------|-------------|
| `"INSERT INTO Tasks (Title...) VALUES (@title...)"` | `_db.Tasks.Add(task); await _db.SaveChangesAsync();` |
| `new SqlCommand(sql, conn)` | LINQ queries |
| Manual mapping SqlDataReader → C# | Automatic mapping |
| Separate SQL files to manage | Migrations track schema changes |

---

## 1. Install EF Core Packages

```bash
# In your MVC project directory
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
```

For SQL Server (production):
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

---

## 2. The Entity / Model

An entity is just a C# class. Properties map to database columns:

```csharp
// Models/TaskItem.cs
public class TaskItem
{
    public int Id { get; set; }              // PK — EF detects by convention (Id or ClassNameId)

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";

    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public int Priority { get; set; } = 2;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }

    // Foreign key — links to Category table
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }  // navigation property
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    // Navigation property — all tasks in this category
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
```

---

## 3. DbContext — The Database Session

```csharp
// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    // Constructor — receives options from DI (connection string, provider)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet<T> = a table. Add one for each entity.
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }

    // Optional: configure mappings in Fluent API (alternative to Data Annotations)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed initial data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work" },
            new Category { Id = 2, Name = "Personal" },
            new Category { Id = 3, Name = "Shopping" }
        );

        // Configure relationship explicitly (EF often infers this)
        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
```

---

## 4. Register in Program.cs

```csharp
// Add to Program.cs (before builder.Build())
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
```

---

## 5. Connection String in appsettings.json

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=taskmanager.db"
  },
  "Logging": { ... }
}
```

For SQL Server:
```json
"Default": "Server=(localdb)\\mssqllocaldb;Database=TaskManager;Trusted_Connection=true"
```

---

## 6. Code-First Migrations

Migrations are C# files that describe database schema changes. They're version control for your database.

```bash
# Step 1: Create first migration (generates a C# migration file)
dotnet ef migrations add InitialCreate

# This creates: Migrations/20240101_InitialCreate.cs

# Step 2: Apply migration (runs SQL against database)
dotnet ef database update

# Check what SQL would run (without running it)
dotnet ef migrations script

# Remove last migration (if you made a mistake, before applying)
dotnet ef migrations remove

# Add migration for a schema change
dotnet ef migrations add AddTaskPriority
dotnet ef database update
```

After running `dotnet ef database update`, the database file (`taskmanager.db`) is created with:
- A `Tasks` table
- A `Categories` table
- A `__EFMigrationsHistory` table (tracks which migrations have run)

---

## 7. Seed Data and Test

```csharp
// Option A: Seed in OnModelCreating (runs with migrations)
// See DbContext above

// Option B: Seed in Program.cs (runs on startup, useful for dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();  // create DB if not exists (alternative to migrations)

    if (!db.Tasks.Any())
    {
        db.Tasks.AddRange(
            new TaskItem { Title = "Set up EF Core", Priority = 3, IsCompleted = true },
            new TaskItem { Title = "Write first migration", Priority = 3 },
            new TaskItem { Title = "Test CRUD operations", Priority = 2 }
        );
        db.SaveChanges();
    }
}
```

---

## Code-First vs Database-First

| Approach | Description | When to use |
|----------|-------------|-------------|
| **Code-First** (this course) | Write C# classes → migrations create the DB | New projects, full control over schema |
| **Database-First** | Existing DB → scaffold C# classes | Legacy databases, DBA-managed schema |
| **Model-First** | Design in visual designer (deprecated) | Rare, avoid |

Code-first is the modern standard for new projects.

---

## Key Takeaways

- EF Core maps C# classes to database tables automatically
- `DbContext` is your database session — one per HTTP request (scoped lifetime)
- `DbSet<T>` represents a table — query it with LINQ
- Migrations track schema changes like git tracks code changes
- Connection strings live in `appsettings.json` — never hard-code them
- Always use `dotnet ef migrations add` before `dotnet ef database update`

---

**Tomorrow Preview:** Day 09 covers EF Core CRUD — reading, writing, updating, and deleting records asynchronously, plus loading related data with `Include()`.
