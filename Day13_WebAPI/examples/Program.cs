// Day 13 — Web API: Simulating REST API behavior in console
// For a real API: dotnet new webapi -n Day13Api && dotnet run

using System.Text.Json;

// ── EXAMPLE 1 — REST API Design ───────────────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: REST API Route Design ===\n");

var routes = new[]
{
    ("GET",    "/api/tasks",             "GetAll",        "Returns all tasks (paginated)"),
    ("GET",    "/api/tasks/{id}",        "GetById",       "Returns single task or 404"),
    ("POST",   "/api/tasks",             "Create",        "Creates task, returns 201"),
    ("PUT",    "/api/tasks/{id}",        "Update",        "Full update, returns 204"),
    ("PATCH",  "/api/tasks/{id}/complete","ToggleComplete","Toggle done, returns 200"),
    ("DELETE", "/api/tasks/{id}",        "Delete",        "Deletes, returns 204"),
    ("GET",    "/api/tasks/stats",       "GetStats",      "Returns aggregate stats"),
};

Console.WriteLine($"{"Method",-7} {"Route",-30} {"Action",-16} Notes");
Console.WriteLine(new string('-', 85));
foreach (var (method, route, action, note) in routes)
    Console.WriteLine($"{method,-7} {route,-30} {action,-16} {note}");

// ── EXAMPLE 2 — Simulated HTTP Responses ──────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Simulated API Responses ===");

var apiStore = new FakeTaskStore();
apiStore.Seed();

// GET /api/tasks
Console.WriteLine("\nGET /api/tasks:");
var getAllResponse = apiStore.GetAll(status: null, page: 1, pageSize: 3);
Console.WriteLine($"  Status: 200 OK");
Console.WriteLine($"  Body: {JsonSerializer.Serialize(getAllResponse, new JsonSerializerOptions { WriteIndented = false })}");

// GET /api/tasks/1
Console.WriteLine("\nGET /api/tasks/1:");
var task1 = apiStore.GetById(1);
Console.WriteLine($"  Status: 200 OK");
Console.WriteLine($"  Body: {JsonSerializer.Serialize(task1)}");

// GET /api/tasks/99 (not found)
Console.WriteLine("\nGET /api/tasks/99:");
var notFound = apiStore.GetById(99);
Console.WriteLine($"  Status: {(notFound == null ? "404 Not Found" : "200 OK")}");
if (notFound == null)
    Console.WriteLine("  Body: {\"message\":\"Task 99 not found\"}");

// POST /api/tasks
Console.WriteLine("\nPOST /api/tasks (body: {\"title\":\"New task\",\"priority\":3}):");
var created = apiStore.Create(new CreateTaskDto("New API task", 3, null));
Console.WriteLine($"  Status: 201 Created");
Console.WriteLine($"  Location: /api/tasks/{created.Id}");
Console.WriteLine($"  Body: {JsonSerializer.Serialize(created)}");

// PUT /api/tasks/1
Console.WriteLine("\nPUT /api/tasks/1 (full update):");
apiStore.Update(1, new UpdateTaskDto(1, "Updated title", 4, true, null));
Console.WriteLine("  Status: 204 No Content");

// DELETE /api/tasks/2
Console.WriteLine("\nDELETE /api/tasks/2:");
apiStore.Delete(2);
Console.WriteLine("  Status: 204 No Content");

// PATCH /api/tasks/3/complete
Console.WriteLine("\nPATCH /api/tasks/3/complete:");
var toggled = apiStore.ToggleComplete(3);
Console.WriteLine($"  Status: 200 OK");
Console.WriteLine($"  Body: {{\"id\":3,\"isCompleted\":{toggled.ToString().ToLower()}}}");

// ── EXAMPLE 3 — API Validation Response ──────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: API Validation (400 Bad Request) ===");

var invalidDto = new CreateTaskDto("", 99, null);  // empty title, priority out of range
var errors = ValidateDto(invalidDto);
if (errors.Any())
{
    Console.WriteLine("POST /api/tasks (invalid body):");
    Console.WriteLine("  Status: 400 Bad Request");
    Console.WriteLine("  Body: {");
    Console.WriteLine("    \"type\": \"https://tools.ietf.org/html/rfc7231#section-6.5.1\",");
    Console.WriteLine("    \"title\": \"One or more validation errors occurred.\",");
    Console.WriteLine("    \"status\": 400,");
    Console.WriteLine("    \"errors\": {");
    foreach (var (field, msg) in errors)
        Console.WriteLine($"      \"{field}\": [\"{msg}\"]");
    Console.WriteLine("    }");
    Console.WriteLine("  }");
}

// ── EXAMPLE 4 — HttpClient Consumption ───────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Consuming API with HttpClient ===");

Console.WriteLine("In a real app (Program.cs):");
Console.WriteLine("  builder.Services.AddHttpClient(\"TaskApi\", c => {");
Console.WriteLine("    c.BaseAddress = new Uri(\"https://api.taskmanager.com/\");");
Console.WriteLine("  });");

Console.WriteLine("\nIn a controller:");
Console.WriteLine("  var client = _httpFactory.CreateClient(\"TaskApi\");");
Console.WriteLine("  var tasks = await client.GetFromJsonAsync<List<TaskDto>>(\"api/tasks\");");
Console.WriteLine("  var created = await client.PostAsJsonAsync(\"api/tasks\", dto);");

// Simulate the JSON that HttpClient receives and deserializes
var jsonResponse = JsonSerializer.Serialize(new[]
{
    new TaskDto(1, "Set up project", true,  3, null),
    new TaskDto(2, "Write tests",    false, 4, DateTime.Today.AddDays(2)),
});
Console.WriteLine("\nSimulated JSON response from API:");
Console.WriteLine(jsonResponse);

// Deserialize it
var deserialized = JsonSerializer.Deserialize<TaskDto[]>(jsonResponse,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
Console.WriteLine($"\nDeserialized to {deserialized?.Length} TaskDto objects");

Console.WriteLine("\n✓ Day 13 complete!");
Console.WriteLine("Create a real API: dotnet new webapi -n TaskManagerApi");

// ── DTOs & Models ─────────────────────────────────────────────────────────────
record TaskDto(int Id, string Title, bool IsCompleted, int Priority, DateTime? DueDate);
record CreateTaskDto(string Title, int Priority, DateTime? DueDate);
record UpdateTaskDto(int Id, string Title, int Priority, bool IsCompleted, DateTime? DueDate);

class FakeTaskStore
{
    private List<TaskDto> _tasks = new();
    private int _nextId = 1;

    public void Seed()
    {
        _tasks.AddRange(new[]
        {
            new TaskDto(_nextId++, "Set up project",    true,  3, null),
            new TaskDto(_nextId++, "Write unit tests",  false, 4, DateTime.Today.AddDays(2)),
            new TaskDto(_nextId++, "Buy groceries",     false, 1, DateTime.Today),
            new TaskDto(_nextId++, "Team meeting",      false, 2, DateTime.Today),
        });
    }

    public object GetAll(string? status, int page, int pageSize)
    {
        var query = _tasks.AsEnumerable();
        if (status == "completed") query = query.Where(t => t.IsCompleted);
        if (status == "pending")   query = query.Where(t => !t.IsCompleted);
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new { data = items, page, pageSize, total = query.Count() };
    }

    public TaskDto? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskDto Create(CreateTaskDto dto)
    {
        var task = new TaskDto(_nextId++, dto.Title, false, dto.Priority, dto.DueDate);
        _tasks.Add(task);
        return task;
    }

    public void Update(int id, UpdateTaskDto dto)
    {
        var idx = _tasks.FindIndex(t => t.Id == id);
        if (idx >= 0) _tasks[idx] = new TaskDto(id, dto.Title, dto.IsCompleted, dto.Priority, dto.DueDate);
    }

    public void Delete(int id) => _tasks.RemoveAll(t => t.Id == id);

    public bool ToggleComplete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return false;
        var idx = _tasks.IndexOf(task);
        _tasks[idx] = task with { IsCompleted = !task.IsCompleted };
        return _tasks[idx].IsCompleted;
    }
}

static List<(string Field, string Error)> ValidateDto(CreateTaskDto dto)
{
    var errors = new List<(string, string)>();
    if (string.IsNullOrWhiteSpace(dto.Title)) errors.Add(("Title", "The Title field is required."));
    if (dto.Priority < 1 || dto.Priority > 5) errors.Add(("Priority", "Priority must be between 1 and 5."));
    return errors;
}
