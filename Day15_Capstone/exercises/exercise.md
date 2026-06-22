# Day 15 Exercises — Capstone: Task Manager

These exercises build the complete application step by step. Work through them in order.

---

## Exercise 1 — Bootstrap the Project

**Task:**
```bash
dotnet new mvc -n TaskManager
cd TaskManager
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore
```

1. Create `Models/TaskItem.cs`, `Models/Category.cs`, `Models/ApplicationUser.cs` (from notes.md)
2. Create `Data/AppDbContext.cs` (from notes.md)
3. Wire up in `Program.cs`:
   - `AddDbContext<AppDbContext>` with SQLite connection string `"Data Source=tasks.db"`
   - `AddIdentity<ApplicationUser, IdentityRole>()...AddEntityFrameworkStores<AppDbContext>()`
   - `UseAuthentication()` and `UseAuthorization()` middleware
4. Run migrations: `dotnet ef migrations add Init && dotnet ef database update`
5. Run `dotnet run` — app should start with no errors

**Expected result:** Browser shows default MVC welcome page. `tasks.db` file exists in project folder.

---

## Exercise 2 — Account: Register & Login

**Task:** Create `Controllers/AccountController.cs` with:
- `GET /account/register` → show register form
- `POST /account/register` → create user via `UserManager<ApplicationUser>`, redirect to Dashboard
- `GET /account/login` → show login form
- `POST /account/login` → authenticate via `SignInManager`, redirect to Dashboard on success
- `POST /account/logout` → sign out, redirect to login

ViewModels:
- `RegisterViewModel`: Email, DisplayName, Password (`[DataType(DataType.Password)]`), ConfirmPassword (`[Compare("Password")]`)
- `LoginViewModel`: Email, Password, RememberMe (bool)

Views (`Views/Account/Register.cshtml` and `Login.cshtml`):
- Use `asp-for` and `asp-validation-for` Tag Helpers
- Show `asp-validation-summary`
- Link between Register and Login pages

**Expected result:** Users can register, log in, and log out. Trying to log in with wrong password shows "Invalid login attempt" error.

---

## Exercise 3 — Tasks CRUD

**Task:** Create the full task management flow:
1. `GET  /tasks`         → list all tasks for the current user
2. `GET  /tasks/create`  → show Create form with category dropdown
3. `POST /tasks`         → create task, redirect with TempData success message
4. `GET  /tasks/{id}/edit` → show Edit form pre-populated
5. `POST /tasks/{id}/edit` → save changes, redirect
6. `POST /tasks/{id}/toggle` → flip IsCompleted, redirect (for checkbox-style complete button)
7. `POST /tasks/{id}/delete` → soft delete, redirect

Requirements:
- All actions have `[Authorize]` (either on controller or attribute)
- All POST actions have `[ValidateAntiForgeryToken]`
- Tasks are always scoped to `User.FindFirstValue(ClaimTypes.NameIdentifier)`
- Use `ITaskService` (from Day 14) — controller has zero direct DB calls
- Category dropdown populated from DB (only user's own categories + global ones)

**Expected result:** Full CRUD working. A logged-in user cannot access another user's tasks (return `Forbid()` if task not found for that userId).

---

## Exercise 4 — Dashboard & ViewComponent

**Task:** Create the Dashboard:
1. `Controllers/DashboardController.cs` with `[Authorize]` on `GET /`
2. Query stats via `ITaskService.GetStatsAsync(userId)` and 5 most recent tasks
3. Create `DashboardViewModel` and pass to view
4. View shows stat cards: Total, Complete, Pending, Overdue
5. Create `TaskStatsViewComponent` class:
   ```csharp
   public class TaskStatsViewComponent : ViewComponent
   {
       private readonly ITaskService _taskService;
       public TaskStatsViewComponent(ITaskService ts) => _taskService = ts;

       public async Task<IViewComponentResult> InvokeAsync(string userId)
       {
           var stats = await _taskService.GetStatsAsync(userId);
           return View(stats);
       }
   }
   ```
6. Create view at `Views/Shared/Components/TaskStats/Default.cshtml`
7. Use in Dashboard: `@await Component.InvokeAsync("TaskStats", new { userId = userId })`

**Expected result:** Dashboard shows accurate task counts. Numbers update as tasks are added/completed.

---

## Exercise 5 — REST API Endpoint

**Task:** Add `Controllers/Api/TasksApiController.cs`:

```csharp
[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksApiController : ControllerBase
{
    private readonly ITaskService _taskService;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public TasksApiController(ITaskService ts) => _taskService = ts;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskDto>), 200)]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll(
        [FromQuery] string? status = null)
    {
        var tasks = await _taskService.GetAllAsync(GetUserId(), status);
        var dtos = tasks.Select(t => new TaskDto(t.Id, t.Title, t.IsCompleted,
            t.Priority, t.DueDate, t.Category?.Name));
        return Ok(dtos);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _taskService.GetStatsAsync(GetUserId());
        return Ok(stats);
    }
}

public record TaskDto(int Id, string Title, bool IsCompleted, int Priority, DateTime? DueDate, string? Category);
```

Add Swagger to `Program.cs` and test at `/swagger`.

**Bonus:** Test the API with curl:
```bash
# After logging in, get the auth cookie from browser DevTools
curl -b "YOUR_COOKIE" https://localhost:5001/api/tasks | python3 -m json.tool
```

**Expected result:** `GET /api/tasks` returns JSON. `GET /api/tasks/stats` returns counts object. Swagger UI shows both endpoints with schemas.
