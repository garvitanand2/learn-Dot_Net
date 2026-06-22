# Day 05 — Real-World Context: Controllers & Routing in Production

## REST-ful URL Design

Well-designed URLs make an API intuitive. Real production apps follow REST conventions:

```
GET    /tasks           → list (with optional ?page=1&sort=date&filter=pending)
GET    /tasks/5         → single task
GET    /tasks/create    → show create form (HTML form, not REST-ful but MVC convention)
POST   /tasks           → create task
GET    /tasks/5/edit    → show edit form
POST   /tasks/5/edit    → update task (MVC uses POST since HTML forms don't support PUT)
POST   /tasks/5/delete  → delete task (MVC uses POST since HTML forms don't support DELETE)

For REST API endpoints (Day 13):
GET    /api/tasks       → JSON list
POST   /api/tasks       → JSON create
PUT    /api/tasks/5     → JSON update
DELETE /api/tasks/5     → JSON delete
```

---

## Route Constraints Prevent Invalid Requests

Without constraints, a bad URL hits your database:
```csharp
// Without constraint — /tasks/abc reaches action, FindAsync("abc") throws
public async Task<IActionResult> Details(int id) {
    var task = await _db.Tasks.FindAsync(id);  // id = 0 from failed parse
}

// With constraint — /tasks/abc returns 404 immediately, never reaches action
[HttpGet("{id:int}")]  // route constraint: id MUST be an integer
public async Task<IActionResult> Details(int id) {
    var task = await _db.Tasks.FindAsync(id);
}
```

In production, route constraints also prevent a class of attacks — bots probing endpoints with unexpected inputs.

---

## Area Routing for Large Applications

When an app has both a public site and an admin panel, use Areas:

```csharp
// Controllers/Admin/TasksController.cs
[Area("Admin")]
[Route("admin/tasks")]
[Authorize(Roles = "Admin")]
public class TasksController : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() { ... }  // GET /admin/tasks

    [HttpGet("{id}/audit")]
    public async Task<IActionResult> AuditLog(int id) { ... }  // GET /admin/tasks/5/audit
}

// Controllers/TasksController.cs (public)
[Route("tasks")]
public class TasksController : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() { ... }  // GET /tasks
}
```

This separates public and admin controllers cleanly, even though both are named `TasksController`.

---

## TempData for Flash Messages

The PRG pattern leaves a problem: after redirect, you can't pass data from POST to GET via ViewBag (it dies). TempData survives one redirect:

```csharp
// In POST Create action
TempData["Success"] = $"Task '{model.Title}' created!";
return RedirectToAction(nameof(Index));

// In GET Index action (after redirect) — TempData is still available
// Nothing needed in controller

// In Views/Tasks/Index.cshtml
@if (TempData["Success"] is string msg) {
    <div class="alert alert-success">@msg</div>
}
```

This pattern appears on every CRUD page in real apps — creates, updates, deletes all show "flash messages" using TempData.

---

## Action Filters for Cross-Cutting Concerns

Instead of repeating logging/validation in every action, use filters:

```csharp
// Custom action filter — runs before/after actions
public class RequestLoggingFilter : IActionFilter
{
    private readonly ILogger _logger;
    public RequestLoggingFilter(ILogger<RequestLoggingFilter> logger) => _logger = logger;

    public void OnActionExecuting(ActionExecutingContext ctx)
        => _logger.LogInformation("Action started: {Action}", ctx.ActionDescriptor.DisplayName);

    public void OnActionExecuted(ActionExecutedContext ctx)
        => _logger.LogInformation("Action completed: {Status}", ctx.HttpContext.Response.StatusCode);
}

// Apply to single action
[ServiceFilter(typeof(RequestLoggingFilter))]
public IActionResult Create() { ... }

// Apply to entire controller
[ServiceFilter(typeof(RequestLoggingFilter))]
public class TasksController : Controller { ... }
```

---

## Connecting to Future Days

- **Day 06:** Your actions call `return View(model)` — tomorrow you build the `.cshtml` view that renders it
- **Day 07:** `ModelState.IsValid` checks Data Annotations on your model — validation happens in the controller
- **Day 09:** `FindAsync(id)`, `ToListAsync()` replace the static list in your controller actions
- **Day 11:** `[Authorize]` attribute on controller protects routes — the framework returns 401/403 before your action even runs
- **Day 13:** `[ApiController]` changes your controller behavior — returns JSON instead of Views
