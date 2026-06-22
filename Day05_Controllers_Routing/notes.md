# Day 05 — Controllers & Routing

**Time estimate:** 60–75 minutes  
**Daily goal:** Master controller action methods, return types, and both conventional and attribute routing.

---

## The Controller in Depth

A Controller is just a C# class that inherits from `Controller`. Every public method in it is an *action* that can respond to HTTP requests.

```csharp
// All controllers live in the Controllers/ folder
// Class name must end with "Controller" — this is a convention
public class TasksController : Controller
{
    // Constructor — dependencies injected here (Day 14)
    // For now we'll use a static list
    private static List<TaskItem> _tasks = new()
    {
        new TaskItem(1, "Buy groceries", false),
        new TaskItem(2, "Write report", true),
        new TaskItem(3, "Call dentist", false),
    };
}
```

---

## Action Return Types

| Return type | Use when | Example |
|-------------|----------|---------|
| `View()` | Returning an HTML view | `return View();` |
| `View(model)` | Passing data to a view | `return View(tasks);` |
| `RedirectToAction(...)` | After POST — redirect to GET | `return RedirectToAction("Index");` |
| `Redirect(url)` | Redirect to any URL | `return Redirect("https://google.com");` |
| `Json(obj)` | Return JSON data | `return Json(task);` |
| `NotFound()` | 404 response | `return NotFound();` |
| `BadRequest()` | 400 response | `return BadRequest("ID required");` |
| `Unauthorized()` | 401 response | `return Unauthorized();` |
| `Content(str)` | Plain text response | `return Content("Hello!");` |
| `File(...)` | File download | `return File(bytes, "application/pdf");` |
| `StatusCode(code)` | Custom HTTP status | `return StatusCode(503);` |

All of these implement `IActionResult`, so declare your return type as `IActionResult` for flexibility.

---

## Conventional Routing

Set up in `Program.cs`:
```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

How URLs map:

| URL | Controller | Action | id |
|-----|-----------|--------|-----|
| `/` | Home | Index | null |
| `/tasks` | Tasks | Index | null |
| `/tasks/details` | Tasks | Details | null |
| `/tasks/details/5` | Tasks | Details | "5" |
| `/tasks/edit/3` | Tasks | Edit | "3" |

---

## Attribute Routing

More explicit. Put the route pattern directly on the controller or action:

```csharp
// Applies prefix to all actions in this controller
[Route("tasks")]
public class TasksController : Controller
{
    // GET /tasks
    [HttpGet("")]
    public IActionResult Index() { ... }

    // GET /tasks/5
    [HttpGet("{id:int}")]
    public IActionResult Details(int id) { ... }

    // GET /tasks/new
    [HttpGet("new")]
    public IActionResult Create() { ... }

    // POST /tasks
    [HttpPost("")]
    public IActionResult Create(TaskItem model) { ... }

    // GET /tasks/5/edit
    [HttpGet("{id:int}/edit")]
    public IActionResult Edit(int id) { ... }

    // POST /tasks/5/edit
    [HttpPost("{id:int}/edit")]
    public IActionResult Edit(int id, TaskItem model) { ... }

    // DELETE /tasks/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) { ... }
}
```

---

## Route Constraints

```csharp
[HttpGet("{id:int}")]        // id must be integer
[HttpGet("{slug:alpha}")]    // only letters
[HttpGet("{name:minlength(3)}")] // at least 3 characters
[HttpGet("{date:datetime}")]  // must be a valid date
[HttpGet("{id:int:min(1)}")]  // integer >= 1
[HttpGet("{id:regex(^[0-9]{{5}}$)}")] // 5-digit number
```

---

## A Complete CRUD Controller

```csharp
[Route("tasks")]
public class TasksController : Controller
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db)
    {
        _db = db;
    }

    // LIST — GET /tasks
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var tasks = await _db.Tasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(tasks);
    }

    // DETAIL — GET /tasks/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    // CREATE FORM — GET /tasks/create
    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();  // shows empty form
    }

    // CREATE SUBMIT — POST /tasks
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItem model)
    {
        if (!ModelState.IsValid) return View(model);  // re-show form with errors
        _db.Tasks.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Task created successfully!";
        return RedirectToAction(nameof(Index));  // PRG pattern
    }

    // EDIT FORM — GET /tasks/5/edit
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        return View(task);
    }

    // EDIT SUBMIT — POST /tasks/5/edit
    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskItem model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        _db.Tasks.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // DELETE — POST /tasks/5/delete (POST because HTML forms can't do DELETE)
    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Task deleted.";
        return RedirectToAction(nameof(Index));
    }
}
```

---

## Route Parameters and Query Strings

```csharp
// URL: /tasks?page=2&sort=date&filter=pending
public IActionResult Index(int page = 1, string? sort = null, string? filter = null)
{
    // page, sort, filter are automatically bound from query string
    // page defaults to 1 if not provided
}

// URL: /tasks/5
public IActionResult Details(int id)
{
    // id comes from route segment
}

// Explicitly binding from different sources
public IActionResult Search(
    [FromQuery] string? q,           // from ?q=...
    [FromRoute] int categoryId,      // from /category/5/search
    [FromHeader] string? apiKey,     // from request header
    [FromBody] SearchFilter? filter  // from JSON body
)
{ ... }
```

---

## The PRG Pattern (Post-Redirect-Get)

After a POST that modifies data, always redirect to prevent duplicate submissions on refresh:

```csharp
// BAD — if user refreshes /tasks after POST, it re-submits the form
[HttpPost]
public IActionResult Create(TaskItem model)
{
    _db.Tasks.Add(model);
    return View("Index");  // ← DON'T do this after POST
}

// GOOD — redirect to GET, browser now shows /tasks, refresh is safe
[HttpPost]
public IActionResult Create(TaskItem model)
{
    _db.Tasks.Add(model);
    return RedirectToAction(nameof(Index));  // ← PRG pattern
}
```

---

## Key Takeaways

- Every public method in a Controller is a potential action
- Use `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]` to restrict HTTP verb
- Route constraints (`:int`, `:alpha`) validate URL segments before the action runs
- Always redirect after POST (PRG pattern) to prevent duplicate submissions
- Use `nameof(Index)` instead of `"Index"` — it's refactor-safe
- `TempData` persists a value for one redirect (unlike `ViewBag` which dies at the action)

---

**Tomorrow Preview:** Day 06 dives into Views — `.cshtml` files, Razor syntax, Tag Helpers, and how data flows from controller to view.
