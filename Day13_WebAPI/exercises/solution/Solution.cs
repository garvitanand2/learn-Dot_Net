// Day 13 — Web API Solutions (Code Reference)
using System.Text.Json;

Console.WriteLine("── Day 13 Solutions: Web API Code Reference ──\n");

// ── SOLUTION 3 — Stats Endpoint Simulation ────────────────────────────────────
Console.WriteLine("=== SOLUTION 3: Stats Endpoint Simulation ===");

var tasks = new List<Task_>
{
    new(1, "Set up project",   true,  3, null),
    new(2, "Write tests",      false, 4, DateTime.Today.AddDays(-2)),
    new(3, "Deploy app",       false, 5, DateTime.Today.AddDays(-1)),
    new(4, "Buy groceries",    false, 1, DateTime.Today.AddDays(5)),
    new(5, "Read book",        true,  2, null),
    new(6, "Fix bug",          false, 4, DateTime.Today.AddDays(1)),
    new(7, "Write docs",       true,  2, null),
    new(8, "Code review",      false, 3, null),
};

var stats = new
{
    total     = tasks.Count,
    completed = tasks.Count(t => t.IsCompleted),
    pending   = tasks.Count(t => !t.IsCompleted),
    overdue   = tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today),
    byPriority = tasks
        .GroupBy(t => t.Priority)
        .OrderBy(g => g.Key)
        .ToDictionary(g => g.Key.ToString(), g => g.Count()),
    completionRate = Math.Round(tasks.Count(t => t.IsCompleted) * 100.0 / tasks.Count, 1)
};

Console.WriteLine($"GET /api/tasks/stats response:");
Console.WriteLine(JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true }));

// ── SOLUTION 1 — Controller Code Reference ────────────────────────────────────
Console.WriteLine("\n=== SOLUTION 1: TasksApiController Code ===");
Console.WriteLine(@"
[ApiController]
[Route(""api/tasks"")]
public class TasksApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public TasksApiController(AppDbContext db) => _db = db;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll(
        [FromQuery] string? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _db.Tasks.AsQueryable();
        if (status == ""completed"") query = query.Where(t => t.IsCompleted);
        if (status == ""pending"")   query = query.Where(t => !t.IsCompleted);
        var tasks = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new TaskDto(t.Id, t.Title, t.IsCompleted, t.Priority, t.DueDate))
            .ToListAsync();
        return Ok(tasks);
    }

    [HttpGet(""{id:int}"")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var t = await _db.Tasks.FindAsync(id);
        return t is null ? NotFound(new { message = $""Task {id} not found"" }) :
            Ok(new TaskDto(t.Id, t.Title, t.IsCompleted, t.Priority, t.DueDate));
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto)
    {
        var task = new TaskItem { Title = dto.Title, Priority = dto.Priority, DueDate = dto.DueDate, CreatedAt = DateTime.UtcNow };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        var result = new TaskDto(task.Id, task.Title, task.IsCompleted, task.Priority, task.DueDate);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, result);
    }

    [HttpPut(""{id:int}"")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        if (id != dto.Id) return BadRequest(new { message = ""ID mismatch"" });
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        task.Title = dto.Title; task.Priority = dto.Priority;
        task.IsCompleted = dto.IsCompleted; task.DueDate = dto.DueDate;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete(""{id:int}"")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        _db.Tasks.Remove(task); await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet(""stats"")]
    public async Task<IActionResult> Stats()
    {
        var all = await _db.Tasks.ToListAsync();
        return Ok(new {
            total = all.Count, completed = all.Count(t => t.IsCompleted),
            pending = all.Count(t => !t.IsCompleted),
            overdue = all.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today),
            completionRate = all.Count > 0 ? Math.Round(all.Count(t => t.IsCompleted) * 100.0 / all.Count, 1) : 0
        });
    }
}

// Program.cs additions for Swagger:
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// After Build():
app.UseSwagger();
app.UseSwaggerUI();
");

Console.WriteLine("\n✓ All Day 13 exercises complete!");

record Task_(int Id, string Title, bool IsCompleted, int Priority, DateTime? DueDate);
