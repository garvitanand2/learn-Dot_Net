// Day 04 — MVC Introduction: Demonstration Program
// This is a CONSOLE simulation of MVC concepts.
// The real thing requires: dotnet new mvc -n TaskManager
// See notes.md for the full project setup.

// ── EXAMPLE 1 — MVC Simulation (Console) ────────────────────────────────────
Console.WriteLine("=== MVC Pattern Simulation ===");
Console.WriteLine("Simulating: GET /tasks/3\n");

// Model — data container
var taskRepository = new InMemoryTaskRepository();
taskRepository.Add(new TaskModel(1, "Build API", "High", false));
taskRepository.Add(new TaskModel(2, "Write tests", "Medium", false));
taskRepository.Add(new TaskModel(3, "Deploy app", "Critical", true));

// Controller — orchestrator
var controller = new TasksController(taskRepository);

// Simulate GET /tasks (Index action)
Console.WriteLine("=== GET /tasks (Index) ===");
var allTasks = controller.Index();
foreach (var t in allTasks) Console.WriteLine($"  {t}");

// Simulate GET /tasks/3 (Details action)
Console.WriteLine("\n=== GET /tasks/3 (Details) ===");
var task = controller.Details(3);
if (task != null) Console.WriteLine($"  Found: {task}");
else Console.WriteLine("  Not found — would return 404");

// Simulate GET /tasks/99 (Not found)
Console.WriteLine("\n=== GET /tasks/99 (Not found) ===");
var missing = controller.Details(99);
Console.WriteLine(missing == null ? "  404 Not Found" : $"  {missing}");

// Simulate POST /tasks (Create action)
Console.WriteLine("\n=== POST /tasks (Create) ===");
var newTask = new TaskModel(0, "Review PR", "Low", false);
controller.Create(newTask);
Console.WriteLine($"  Created. Total tasks: {taskRepository.GetAll().Count()}");

// ── EXAMPLE 2 — Middleware Pipeline Simulation ────────────────────────────────
Console.WriteLine("\n=== Middleware Pipeline Simulation ===");

var pipeline = new MiddlewarePipeline();
pipeline.Use("HTTPS Redirect", req => {
    if (!req.IsHttps) { Console.WriteLine($"  → Redirect to HTTPS"); req.Url = "https://" + req.Url; }
});
pipeline.Use("Static Files", req => {
    if (req.Url.Contains(".css") || req.Url.Contains(".js"))
        throw new ShortCircuitException("Serve static file");
});
pipeline.Use("Routing", req => {
    Console.WriteLine($"  → Route matched: {req.Url}");
});
pipeline.Use("Authorization", req => {
    if (req.RequiresAuth && !req.IsAuthenticated)
        throw new ShortCircuitException("401 Unauthorized");
});
pipeline.Use("MVC Handler", req => {
    Console.WriteLine($"  → Controller action executed");
});

// Test 1: Normal authenticated request
var req1 = new FakeRequest("https://app.com/tasks", requiresAuth: true, isAuth: true);
Console.WriteLine("\nRequest: GET /tasks (authenticated)");
pipeline.Execute(req1);

// Test 2: Unauthenticated request
var req2 = new FakeRequest("https://app.com/tasks", requiresAuth: true, isAuth: false);
Console.WriteLine("\nRequest: GET /tasks (not authenticated)");
pipeline.Execute(req2);

// Test 3: Static file
var req3 = new FakeRequest("https://app.com/site.css", requiresAuth: false, isAuth: false);
Console.WriteLine("\nRequest: GET /site.css");
pipeline.Execute(req3);

// ── EXAMPLE 3 — Route Pattern Matching ──────────────────────────────────────
Console.WriteLine("\n=== Route Pattern Matching ===");

string[] urls = {
    "/",
    "/tasks",
    "/tasks/5",
    "/tasks/edit/3",
    "/home/about",
    "/api/tasks"
};

foreach (var url in urls)
{
    var route = RouteParser.Parse(url);
    Console.WriteLine($"  {url,-25} → controller={route.controller}, action={route.action}, id={route.id ?? "null"}");
}

Console.WriteLine("\n✓ Day 04 simulation complete!");
Console.WriteLine("\nNext step: Create a real MVC project with:");
Console.WriteLine("  dotnet new mvc -n TaskManager");
Console.WriteLine("  cd TaskManager && dotnet run");

// ── Supporting Classes ────────────────────────────────────────────────────────

// MODEL
record TaskModel(int Id, string Title, string Priority, bool IsCompleted)
{
    public override string ToString()
        => $"[{Id}] {Title} | {Priority} | {(IsCompleted ? "Done" : "Pending")}";
}

// REPOSITORY (would be EF Core DbContext in real app)
class InMemoryTaskRepository
{
    private List<TaskModel> _tasks = new();

    public void Add(TaskModel task) => _tasks.Add(task);

    public IEnumerable<TaskModel> GetAll() => _tasks;

    public TaskModel? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Create(TaskModel task)
    {
        int newId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
        _tasks.Add(task with { Id = newId });
    }
}

// CONTROLLER
class TasksController
{
    private readonly InMemoryTaskRepository _repo;

    public TasksController(InMemoryTaskRepository repo) { _repo = repo; }

    // GET /tasks → View(allTasks)
    public IEnumerable<TaskModel> Index() => _repo.GetAll();

    // GET /tasks/{id} → View(task) or NotFound
    public TaskModel? Details(int id) => _repo.GetById(id);

    // POST /tasks → redirect to Index
    public void Create(TaskModel model) => _repo.Create(model);
}

// MIDDLEWARE SIMULATION
class FakeRequest
{
    public string Url { get; set; }
    public bool IsHttps { get; }
    public bool RequiresAuth { get; }
    public bool IsAuthenticated { get; }

    public FakeRequest(string url, bool requiresAuth, bool isAuth)
    {
        Url = url;
        IsHttps = url.StartsWith("https");
        RequiresAuth = requiresAuth;
        IsAuthenticated = isAuth;
    }
}

class ShortCircuitException : Exception
{
    public ShortCircuitException(string message) : base(message) { }
}

class MiddlewarePipeline
{
    private List<(string Name, Action<FakeRequest> Handler)> _middlewares = new();

    public void Use(string name, Action<FakeRequest> handler) => _middlewares.Add((name, handler));

    public void Execute(FakeRequest req)
    {
        foreach (var (name, handler) in _middlewares)
        {
            try
            {
                Console.WriteLine($"  [{name}]");
                handler(req);
            }
            catch (ShortCircuitException ex)
            {
                Console.WriteLine($"  ✗ Short-circuit: {ex.Message}");
                return;
            }
        }
        Console.WriteLine("  ✓ Response sent");
    }
}

// ROUTE PARSER
static class RouteParser
{
    public static (string controller, string action, string? id) Parse(string url)
    {
        var parts = url.Trim('/').Split('/');
        return parts.Length switch
        {
            0 => ("Home", "Index", null),
            1 when parts[0] == "" => ("Home", "Index", null),
            1 => (Capitalize(parts[0]), "Index", null),
            2 => (Capitalize(parts[0]), Capitalize(parts[1]), null),
            3 => (Capitalize(parts[0]), Capitalize(parts[1]), parts[2]),
            _ => (Capitalize(parts[0]), Capitalize(parts[1]), parts[2])
        };
    }

    static string Capitalize(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];
}
