# Day 01 — Real-World Context: C# Basics in ASP.NET MVC

## Where You'll Use This Today's Material

### Variables and Types in MVC Models

Every MVC model is just a class with typed properties. The types you learned today map directly:

```csharp
// A real Task model in a Task Manager app
public class TaskItem
{
    public int Id { get; set; }              // int — primary key
    public string Title { get; set; } = ""; // string — task name
    public bool IsCompleted { get; set; }   // bool — checkbox state
    public DateTime DueDate { get; set; }   // DateTime — another common type
    public decimal? EstimatedHours { get; set; }  // decimal? — nullable, optional
}
```

When a user fills out a "Create Task" form, ASP.NET MVC reads the form fields and automatically puts values into these typed properties. The type system catches mismatches at compile time.

---

### String Interpolation in Views and Controllers

You'll use `$""` constantly in controllers and Razor views:

```csharp
// In a controller — building redirect messages
TempData["Message"] = $"Task '{taskTitle}' was created successfully.";

// In a Razor view (.cshtml)
<h1>Welcome, @Model.UserName!</h1>
<p>You have @Model.TaskCount pending tasks.</p>
<p>Due: @Model.DueDate.ToString("MMM dd, yyyy")</p>
```

---

### Null Handling in Controller Actions

Real MVC controllers deal with nulls constantly — database records might not exist, query parameters might be missing:

```csharp
// In a Tasks controller
public async Task<IActionResult> Details(int? id)
{
    // ?. and ?? prevent NullReferenceException
    if (id is null) return BadRequest("ID is required");

    var task = await _db.Tasks.FindAsync(id);

    // Database returns null if record doesn't exist
    if (task is null) return NotFound();

    string assignee = task.AssigneeEmail ?? "Unassigned";
    string preview = task.Description?.Substring(0, 50) ?? "No description";

    return View(task);
}
```

---

### TryParse for Query String Parameters

URL query strings are always strings. Safe parsing matters:

```csharp
// GET /tasks?page=2&pageSize=abc
public IActionResult Index(string? page, string? pageSize)
{
    // User might type garbage in URL — TryParse keeps app alive
    int currentPage = int.TryParse(page, out int p) ? p : 1;
    int size = int.TryParse(pageSize, out int s) ? s : 10;

    var tasks = _db.Tasks.Skip((currentPage - 1) * size).Take(size).ToList();
    return View(tasks);
}
```

---

### Type Conversion in API Response Formatting

When your Day 13 Web API returns data, you'll format values:

```csharp
// API response object
return Ok(new {
    id = task.Id,
    title = task.Title,
    isCompleted = task.IsCompleted,
    estimatedHours = task.EstimatedHours?.ToString("F1") ?? "N/A",
    createdAt = task.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")  // ISO 8601
});
```

---

## Why This Matters in Production

**Banking portal:** Account balance is `decimal` (never `double` — floating point errors can produce $0.0000000001 discrepancies that compound over millions of transactions).

**E-commerce site:** Product availability is `int? stock` — null means "unlimited" (digital goods), 0 means "sold out", positive means quantity available. The `??` operator then shows "In Stock" vs the actual count.

**Task manager:** Due dates are `DateTime?` — null means "no deadline." Using `?.ToString("MMM dd")` avoids crashes when displaying optional dates.

---

## Connecting to Future Days

- **Day 02:** Everything you write today will go *inside* classes (OOP). Types become properties.
- **Day 07:** Data Annotations like `[Required]`, `[Range]` build on the same types you used today.
- **Day 10:** When a form is submitted, MVC uses type conversion to turn raw strings into your typed model properties — the same conversion you practiced today.

The C# type system is the foundation. Every day builds on it.
