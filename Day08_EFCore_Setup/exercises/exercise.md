# Day 08 Exercises — EF Core Setup

**Setup:** Create a real MVC project: `dotnet new mvc -n Day08Exercise`
Then add packages and set up as described in notes.md.

---

## Exercise 1 — Design Your Schema

**Task:** Design the database schema for a blog application. Draw (or write) the entity relationships:
- `BlogPost`: Id, Title, Content, Slug (unique URL segment), IsPublished, PublishedAt, AuthorId (FK), CategoryId (FK)
- `Author`: Id, Name, Email, Bio
- `Category`: Id, Name, Description
- `Tag`: Id, Name
- `PostTag`: many-to-many join between BlogPost and Tag

Write the C# entity classes with proper navigation properties. Don't add to a project yet — just write the classes.

**Hint:** For many-to-many, EF Core 5+ handles it automatically. Just put `ICollection<Tag> Tags` in BlogPost and `ICollection<BlogPost> Posts` in Tag.

---

## Exercise 2 — Set Up DbContext

**Task:** In your MVC project:
1. Create `Models/TaskItem.cs` and `Models/Category.cs` (from notes.md)
2. Create `Data/AppDbContext.cs` with `DbSet<TaskItem>` and `DbSet<Category>`
3. Add seed data for 3 categories in `OnModelCreating`
4. Register in `Program.cs` with SQLite
5. Add connection string to `appsettings.json`

**Expected result:** Project compiles without errors.

---

## Exercise 3 — First Migration

**Task:** Run your first migration:
1. `dotnet ef migrations add InitialCreate`
2. Open the generated migration file in `Migrations/` — read the `Up()` and `Down()` methods
3. `dotnet ef database update`
4. Use a SQLite viewer (like DB Browser for SQLite, free download) to confirm the tables were created

**Expected result:** 
- `Migrations/` folder exists with your migration file
- `taskmanager.db` file created
- Tables `Tasks`, `Categories`, `__EFMigrationsHistory` exist

---

## Exercise 4 — Schema Evolution

**Task:** Add a new field to `TaskItem`: `string? Tags` (comma-separated tags, e.g., "urgent,backend").

1. Add the property to the model
2. Create a new migration: `dotnet ef migrations add AddTaskTags`
3. Apply it: `dotnet ef database update`
4. Verify the `Tags` column was added to the database

Then, add another field `bool IsFavorite` and create another migration.

**Expected result:** 3 migration files, all applied to the database.

---

## Exercise 5 — Context Investigation

**Task:** Write a console simulation (or use your MVC project) that:
1. Demonstrates what happens with different lifetime registrations:
   - `AddDbContext` (Scoped) — creates new context per request
   - `AddDbContextFactory` — creates when you call CreateDbContext()
2. Shows the difference between `EnsureCreated()` and `Database.Migrate()`:
   - `EnsureCreated()` creates schema without creating migration history
   - `Database.Migrate()` runs pending migrations

Write comments explaining why DbContext should be Scoped (not Singleton) in a web app.

**Hint:**  
Singleton DbContext would share state across ALL requests — if two users query at the same time, their data could interfere. Scoped creates a fresh context per HTTP request, so each user's query is independent.
