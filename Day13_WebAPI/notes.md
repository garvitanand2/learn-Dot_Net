# Day 13 — Web API with ASP.NET Core

**Time estimate:** 60–75 minutes  
**Daily goal:** Build a RESTful API that returns JSON, test it with Swagger, and consume it with HttpClient.

---

## MVC vs API — What Changes

| | MVC Controller | API Controller |
|--|---|---|
| Base class | `Controller` | `ControllerBase` |
| Attribute | `[Route("tasks")]` | `[ApiController] [Route("api/tasks")]` |
| Returns | `IActionResult` → View/Redirect | `ActionResult<T>` → JSON |
| Validation | `ModelState.IsValid` manual check | Auto 400 if model invalid |
| Request format | `application/x-www-form-urlencoded` (forms) | `application/json` |
| Response format | HTML | JSON |

---

## 1. Enable Swagger

```bash
dotnet add package Swashbuckle.AspNetCore
```

```csharp
// Program.cs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new() { Title = "Task Manager API", Version = "v1" });
});

// After app.Build():
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();  // Navigate to /swagger in browser
}
```

---

## 2. The API Controller

```csharp
[ApiController]
[Route("api/tasks")]
public class TasksApiController : ControllerBase  // NOT Controller
{
    private readonly AppDbContext _db;

    public TasksApiController(AppDbContext db) { _db = db; }

    // GET /api/tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _db.Tasks.AsQueryable();
        if (status == "completed") query = query.Where(t => t.IsCompleted);
        if (status == "pending")   query = query.Where(t => !t.IsCompleted);

        var tasks = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskDto(t.Id, t.Title, t.IsCompleted, t.Priority, t.DueDate))
            .ToListAsync();

        return Ok(tasks);
    }

    // GET /api/tasks/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound(new { message = $"Task {id} not found" });

        return Ok(new TaskDto(task.Id, task.Title, task.IsCompleted, task.Priority, task.DueDate));
    }

    // POST /api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto)
    {
        // [ApiController] auto-validates and returns 400 if ModelState.IsValid == false
        var task = new TaskItem
        {
            Title       = dto.Title,
            Priority    = dto.Priority,
            DueDate     = dto.DueDate,
            CreatedAt   = DateTime.UtcNow,
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        var result = new TaskDto(task.Id, task.Title, task.IsCompleted, task.Priority, task.DueDate);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, result);
        // → HTTP 201 Created with Location: /api/tasks/5 header
    }

    // PUT /api/tasks/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        if (id != dto.Id) return BadRequest(new { message = "ID mismatch" });

        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();

        task.Title       = dto.Title;
        task.Priority    = dto.Priority;
        task.IsCompleted = dto.IsCompleted;
        task.DueDate     = dto.DueDate;
        task.UpdatedAt   = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();  // HTTP 204 — success with no response body
    }

    // DELETE /api/tasks/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/tasks/5/complete — toggle completion
    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();

        task.IsCompleted = !task.IsCompleted;
        task.UpdatedAt   = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { id = task.Id, isCompleted = task.IsCompleted });
    }
}
```

---

## 3. DTOs (Data Transfer Objects)

Don't expose domain models directly to the API — use DTOs:

```csharp
// Request DTOs (what client sends)
public record CreateTaskDto(
    [Required, StringLength(100)] string Title,
    [Range(1, 5)] int Priority = 2,
    DateTime? DueDate = null
);

public record UpdateTaskDto(
    int Id,
    [Required, StringLength(100)] string Title,
    [Range(1, 5)] int Priority,
    bool IsCompleted,
    DateTime? DueDate
);

// Response DTO (what client receives)
public record TaskDto(
    int Id,
    string Title,
    bool IsCompleted,
    int Priority,
    DateTime? DueDate
);
```

---

## 4. Testing with cURL

```bash
# GET all
curl https://localhost:5001/api/tasks

# GET with filter
curl "https://localhost:5001/api/tasks?status=pending&page=1&pageSize=5"

# GET by id
curl https://localhost:5001/api/tasks/1

# POST — create task
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"New API task","priority":3}'

# PUT — update
curl -X PUT https://localhost:5001/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"title":"Updated","priority":4,"isCompleted":false}'

# DELETE
curl -X DELETE https://localhost:5001/api/tasks/1

# PATCH — toggle complete
curl -X PATCH https://localhost:5001/api/tasks/1/complete
```

---

## 5. Consuming an API with HttpClient

```csharp
// Register named HttpClient in Program.cs
builder.Services.AddHttpClient("TaskApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Use in controller or service
public class TaskApiConsumerController : Controller
{
    private readonly IHttpClientFactory _httpFactory;

    public TaskApiConsumerController(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpFactory.CreateClient("TaskApi");
        var response = await client.GetAsync("api/tasks");
        response.EnsureSuccessStatusCode();

        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>();
        return View(tasks);
    }
}
```

---

## HTTP Status Code Reference

| Status | When to use |
|--------|-------------|
| 200 OK | Successful GET, PUT, PATCH |
| 201 Created | Successful POST (include `Location` header) |
| 204 No Content | Successful PUT, PATCH, DELETE (no response body) |
| 400 Bad Request | Invalid request data (validation failed) |
| 401 Unauthorized | Not authenticated |
| 403 Forbidden | Authenticated but not authorized |
| 404 Not Found | Resource doesn't exist |
| 409 Conflict | Resource already exists (duplicate) |
| 422 Unprocessable Entity | Semantically invalid (e.g., date in the past) |
| 500 Internal Server Error | Unexpected server error (don't return manually) |

---

## Key Takeaways

- `[ApiController]` enables auto model validation (400 on invalid), `[FromBody]` inference, and problem details responses
- Use `ControllerBase` (not `Controller`) — API controllers don't need View support
- `CreatedAtAction()` returns 201 with proper `Location` header — clients know where to find the new resource
- Use DTOs, not domain models, to control what fields are exposed and accepted
- Test with Swagger UI during development — it auto-generates a UI from your routes
- `HttpClient` should be registered and reused via `IHttpClientFactory`, never `new HttpClient()` (socket exhaustion)

---

**Tomorrow Preview:** Day 14 covers Dependency Injection — the pattern that makes your controllers testable and your services swappable.
