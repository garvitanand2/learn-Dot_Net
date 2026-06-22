# Day 08 — Real-World Context: EF Core Setup in Production

## How Migrations Work in a Team

When multiple developers work on the same codebase, migrations act like database version control:

```bash
# Developer A adds a Category model
git checkout -b feature/categories
dotnet ef migrations add AddCategories
git commit -m "Add Category entity and migration"
git push && (create PR)

# Developer B, after merging:
git pull
dotnet ef database update   # applies Developer A's migration to local DB

# Multiple pending migrations are applied in chronological order
# 20250615_InitialCreate
# 20250620_AddCategories       ← Developer A's
# 20250622_AddTaskPriority     ← Developer B's
```

In CI/CD:
```bash
# Dockerfile or deployment script
dotnet ef database update  # or: dotnet run --migrate-only
```

---

## Production DbContext with Interceptors

Real production apps add cross-cutting concerns to the DbContext:

```csharp
// Data/AppDbContext.cs (production version)
public class AppDbContext : DbContext
{
    private readonly ICurrentUserService _currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }

    // Automatically set CreatedAt and UpdatedAt on save
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedById = _currentUser.UserId;
            }
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(ct);
    }

    // Multi-tenant: automatically filter to current tenant's data
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>()
            .HasQueryFilter(t => !t.IsDeleted);  // global soft-delete filter
    }
}
```

---

## SQLite vs SQL Server — When to Switch

| Scenario | Use |
|----------|-----|
| Development / learning | SQLite — no server to install, file-based |
| Production: single server, < 100 concurrent users | SQLite works |
| Production: multiple servers, high concurrency | SQL Server / PostgreSQL |
| Production: cloud-native | Azure SQL / AWS RDS / Supabase |

EF Core is provider-agnostic — you change the connection string and provider package. Your C# code stays the same.

---

## Avoiding the N+1 Query Problem

A common mistake when starting with EF Core:

```csharp
// BAD — N+1 queries:
var tasks = await _db.Tasks.ToListAsync();  // 1 query
foreach (var task in tasks) {
    var cat = task.Category;  // N queries (one per task!)
    Console.WriteLine($"{task.Title} in {cat?.Name}");
}

// GOOD — 1 query with JOIN:
var tasks = await _db.Tasks
    .Include(t => t.Category)   // tells EF Core to JOIN categories
    .ToListAsync();              // single SQL query
foreach (var task in tasks) {
    Console.WriteLine($"{task.Title} in {task.Category?.Name}");
}
```

The `Include()` method generates a SQL JOIN. Without it, EF Core executes a separate SELECT for each navigation property access (N+1 queries).

---

## Connection String Safety

Never commit real database credentials:

```json
// appsettings.json — safe to commit (no credentials)
{
  "ConnectionStrings": {
    "Default": "Data Source=taskmanager.db"
  }
}

// appsettings.Development.json — NOT committed (in .gitignore)
{
  "ConnectionStrings": {
    "Default": "Server=prod-db;Database=Tasks;User Id=app;Password=MySecretP@ss"
  }
}
```

In production, use environment variables or a secret manager (Azure Key Vault, AWS Secrets Manager).

---

## Connecting to Future Days

- **Day 09:** `ToListAsync()`, `FindAsync()`, `SaveChangesAsync()` — the CRUD operations on your DbContext
- **Day 10:** When a form is submitted, `ModelState.IsValid` runs BEFORE you call `_db.Tasks.Add(model)` — the two systems work together
- **Day 11:** ASP.NET Core Identity adds its own tables (`AspNetUsers`, `AspNetRoles`) to YOUR DbContext — you'll extend it
- **Day 15:** The capstone uses everything from today — the full EF Core stack
