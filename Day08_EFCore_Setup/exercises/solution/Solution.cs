// Day 08 — EF Core Setup: Solutions (Console Simulation)
// For exercises 2-5, you need a real MVC project. This file shows the code.

// ── SOLUTION 1 — Blog Schema Design ──────────────────────────────────────────
Console.WriteLine("── Exercise 1: Blog Schema Entity Classes ──");
Console.WriteLine(@"
// Models/Author.cs
public class Author {
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = """";
    [Required, EmailAddress]      public string Email { get; set; } = """";
    public string? Bio { get; set; }
    public ICollection<BlogPost> Posts { get; set; } = new List<BlogPost>();
}

// Models/Category.cs
public class Category {
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = """";
    public string? Description { get; set; }
    public ICollection<BlogPost> Posts { get; set; } = new List<BlogPost>();
}

// Models/Tag.cs
public class Tag {
    public int Id { get; set; }
    [Required, StringLength(30)] public string Name { get; set; } = """";
    public ICollection<BlogPost> Posts { get; set; } = new List<BlogPost>();
}

// Models/BlogPost.cs
public class BlogPost {
    public int Id { get; set; }
    [Required, StringLength(200)]  public string Title { get; set; } = """";
    [Required]                     public string Content { get; set; } = """";
    [Required, StringLength(200)]  public string Slug { get; set; } = """";
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // FKs and navigation properties
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Many-to-many (EF Core 5+ auto junction table)
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
");

// ── SOLUTION 2 — DbContext Setup Code ─────────────────────────────────────────
Console.WriteLine("── Exercise 2: AppDbContext & Program.cs ──");
Console.WriteLine(@"
// Data/AppDbContext.cs
public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = ""Work"" },
            new Category { Id = 2, Name = ""Personal"" },
            new Category { Id = 3, Name = ""Shopping"" }
        );
    }
}

// appsettings.json
{
  ""ConnectionStrings"": {
    ""Default"": ""Data Source=taskmanager.db""
  }
}

// Program.cs additions
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString(""Default"")));
");

// ── SOLUTION 3 — Migration Explained ──────────────────────────────────────────
Console.WriteLine("── Exercise 3: Migration File Structure ──");
Console.WriteLine(@"
// Generated Migrations/20250101000000_InitialCreate.cs
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Creates Categories table first (Tasks has FK to Categories)
        migrationBuilder.CreateTable(
            name: ""Categories"",
            columns: table => new {
                Id = table.Column<int>(nullable: false)
                    .Annotation(""Sqlite:Autoincrement"", true),
                Name = table.Column<string>(maxLength: 50, nullable: false)
            },
            constraints: table => table.PrimaryKey(""PK_Categories"", x => x.Id));

        // Creates Tasks table with FK
        migrationBuilder.CreateTable(
            name: ""Tasks"",
            columns: table => new {
                Id = table.Column<int>(nullable: false)
                    .Annotation(""Sqlite:Autoincrement"", true),
                Title = table.Column<string>(maxLength: 100, nullable: false),
                IsCompleted = table.Column<bool>(nullable: false),
                Priority = table.Column<int>(nullable: false),
                DueDate = table.Column<DateTime>(nullable: true),
                CategoryId = table.Column<int>(nullable: true)
            },
            constraints: table => {
                table.PrimaryKey(""PK_Tasks"", x => x.Id);
                table.ForeignKey(""FK_Tasks_Categories_CategoryId"",
                    x => x.CategoryId, ""Categories"", ""Id"",
                    onDelete: ReferentialAction.SetNull);
            });

        // Seed data
        migrationBuilder.InsertData(""Categories"", new[] { ""Id"", ""Name"" },
            new object[,] { { 1, ""Work"" }, { 2, ""Personal"" }, { 3, ""Shopping"" } });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Reverse — DROP tables in reverse dependency order
        migrationBuilder.DropTable(name: ""Tasks"");
        migrationBuilder.DropTable(name: ""Categories"");
    }
}
");

// ── SOLUTION 5 — DbContext Lifetime Explanation ───────────────────────────────
Console.WriteLine("── Exercise 5: DbContext Lifetime ──");
Console.WriteLine(@"
// WHY DbContext must be Scoped, not Singleton:

// Scoped (CORRECT):
builder.Services.AddDbContext<AppDbContext>(...);  // Scoped by default
// One DbContext per HTTP request. Each request gets its own:
// - Change tracker (which entities were modified)
// - Connection (to avoid blocking other requests)
// - Transaction scope

// Singleton (DANGEROUS) — DO NOT DO THIS:
builder.Services.AddSingleton<AppDbContext>(...);
// Problems:
// 1. Thread safety: DbContext is not thread-safe. Two simultaneous requests
//    would share the same instance → data corruption, race conditions.
// 2. Memory leak: The change tracker accumulates all queried entities forever.
//    After 10,000 requests, it holds 10,000 objects in memory.
// 3. Stale data: Entity loaded in request #1 is cached. Request #2 sees
//    the cached (potentially outdated) version even after DB update.

// EnsureCreated() vs Migrate():
// db.Database.EnsureCreated()
//   → Creates schema if DB doesn't exist (no migrations)
//   → Does NOT create __EFMigrationsHistory table
//   → Good for tests with in-memory DB
//   → BAD for production (can't evolve schema)
//
// db.Database.Migrate()
//   → Runs any pending migrations
//   → Creates __EFMigrationsHistory
//   → GOOD for production (controlled, reversible schema changes)
//   → Safe to call on startup: if all migrations already applied, does nothing
");

Console.WriteLine("\n✓ All Day 08 exercises complete!");
Console.WriteLine("Run: dotnet ef migrations add InitialCreate && dotnet ef database update");
