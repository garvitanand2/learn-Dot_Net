// Day 05 — Controllers & Routing: Console Simulation
// This simulates routing logic. For a real web project:
// dotnet new mvc -n Day05Demo && cd Day05Demo && dotnet run

// ── EXAMPLE 1 — Route Matching Simulator ────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Route Matching ===");

var router = new SimpleRouter();
router.AddRoute("GET",  "tasks",              "Tasks", "Index");
router.AddRoute("GET",  "tasks/{id:int}",     "Tasks", "Details");
router.AddRoute("GET",  "tasks/create",       "Tasks", "Create");
router.AddRoute("POST", "tasks",              "Tasks", "Create");
router.AddRoute("GET",  "tasks/{id:int}/edit","Tasks", "Edit");
router.AddRoute("POST", "tasks/{id:int}/edit","Tasks", "Edit");
router.AddRoute("POST", "tasks/{id:int}/delete","Tasks","Delete");
router.AddRoute("GET",  "home",               "Home", "Index");

string[] testRequests = {
    "GET  /tasks",
    "GET  /tasks/5",
    "GET  /tasks/create",
    "POST /tasks",
    "GET  /tasks/3/edit",
    "POST /tasks/3/delete",
    "GET  /tasks/abc",        // fails :int constraint
    "GET  /products",         // no route
};

foreach (var req in testRequests)
{
    var parts = req.Split("  ");
    var match = router.Match(parts[0], parts[1].TrimStart('/'));
    Console.WriteLine($"  {req,-25} → {match}");
}

// ── EXAMPLE 2 — Return Type Decision Tree ────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Return Type Decisions ===");

var taskStore = new TaskStore();
taskStore.Add(new Task(1, "Build API", false));
taskStore.Add(new Task(2, "Write docs", true));

var controller = new FakeTasksController(taskStore);

// Simulate various actions
Console.WriteLine("\nGET /tasks (Index):");
var indexResult = controller.Index();
Console.WriteLine($"  → {indexResult}");

Console.WriteLine("\nGET /tasks/1 (Details - found):");
var detailsResult = controller.Details(1);
Console.WriteLine($"  → {detailsResult}");

Console.WriteLine("\nGET /tasks/99 (Details - not found):");
var notFoundResult = controller.Details(99);
Console.WriteLine($"  → {notFoundResult}");

Console.WriteLine("\nPOST /tasks (Create - valid model):");
var createResult = controller.Create(new Task(0, "New task", false));
Console.WriteLine($"  → {createResult}");

Console.WriteLine("\nPOST /tasks (Create - invalid model):");
var invalidResult = controller.Create(new Task(0, "", false)); // empty title = invalid
Console.WriteLine($"  → {invalidResult}");

Console.WriteLine("\nGET /tasks/api (JSON):");
var jsonResult = controller.GetJson();
Console.WriteLine($"  → {jsonResult}");

// ── EXAMPLE 3 — Query String & Route Parameter Binding ───────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Parameter Binding ===");

// Simulate Index with filters (mirrors real MVC binding)
string[] queryStrings = {
    "",                              // no params → defaults
    "?page=2",                       // page override
    "?page=1&sort=date&filter=pending",
    "?sort=title&filter=completed",
};

foreach (var qs in queryStrings)
{
    var parsed = ParseQueryString(qs);
    int page       = GetInt(parsed, "page", 1);
    string sort    = GetStr(parsed, "sort", "created");
    string? filter = GetStrOrNull(parsed, "filter");

    Console.WriteLine($"  QS: '{qs,-40}' → page={page}, sort={sort}, filter={filter ?? "null"}");
}

// ── EXAMPLE 4 — PRG Pattern Demonstration ────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: PRG Pattern ===");

Console.WriteLine("Scenario: User submits 'Create Task' form\n");
Console.WriteLine("WITHOUT PRG (bad):");
Console.WriteLine("  POST /tasks/create");
Console.WriteLine("  → Controller adds task, returns View('Index')");
Console.WriteLine("  → Browser is still AT POST /tasks/create");
Console.WriteLine("  → User presses F5 (refresh)");
Console.WriteLine("  → DUPLICATE: Browser re-submits the POST!");
Console.WriteLine("  → Another task is created! 😱");

Console.WriteLine("\nWITH PRG (good):");
Console.WriteLine("  POST /tasks/create");
Console.WriteLine("  → Controller adds task, returns Redirect('/tasks')");
Console.WriteLine("  → Browser follows redirect, makes GET /tasks");
Console.WriteLine("  → Browser is now AT GET /tasks");
Console.WriteLine("  → User presses F5");
Console.WriteLine("  → Safe: browser just re-fetches the list ✓");

Console.WriteLine("\n✓ Day 05 complete!");

// ── Supporting Classes ────────────────────────────────────────────────────────
record Task(int Id, string Title, bool IsCompleted);

class TaskStore
{
    private List<Task> _tasks = new();
    public void Add(Task t) => _tasks.Add(t);
    public IEnumerable<Task> GetAll() => _tasks;
    public Task? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);
    public bool IsValid(Task t) => !string.IsNullOrWhiteSpace(t.Title);
    public void Create(Task t) { int id = _tasks.Any() ? _tasks.Max(x => x.Id) + 1 : 1; _tasks.Add(t with { Id = id }); }
}

class FakeTasksController
{
    private readonly TaskStore _store;
    public FakeTasksController(TaskStore store) => _store = store;

    public string Index()
    {
        var tasks = _store.GetAll().ToList();
        return $"View('Index') with {tasks.Count} tasks: " + string.Join(", ", tasks.Select(t => t.Title));
    }

    public string Details(int id)
    {
        var task = _store.GetById(id);
        return task != null ? $"View('Details') — [{task.Id}] {task.Title}" : "NotFound() → 404";
    }

    public string Create(Task model)
    {
        if (!_store.IsValid(model)) return "View('Create') with validation errors";
        _store.Create(model);
        return "RedirectToAction('Index') — task created, PRG applied";
    }

    public string GetJson()
    {
        var data = _store.GetAll().Select(t => new { t.Id, t.Title, t.IsCompleted });
        return $"Json({string.Join(", ", data.Select(d => $"{{id:{d.Id},title:'{d.Title}',done:{d.IsCompleted}}}"))})";
    }
}

class SimpleRouter
{
    private record Route(string Method, string Pattern, string Controller, string Action);
    private List<Route> _routes = new();

    public void AddRoute(string method, string pattern, string controller, string action)
        => _routes.Add(new Route(method.ToUpper(), pattern, controller, action));

    public string Match(string method, string url)
    {
        url = url.TrimStart('/');
        foreach (var route in _routes)
        {
            if (route.Method != method.ToUpper()) continue;
            var (matched, routeValues) = MatchPattern(route.Pattern, url);
            if (matched) return $"{route.Controller}Controller.{route.Action}({string.Join(", ", routeValues.Select(kv => $"{kv.Key}={kv.Value}"))})";
        }
        return "404 Not Found";
    }

    private (bool, Dictionary<string, string>) MatchPattern(string pattern, string url)
    {
        var patternParts = pattern.Split('/');
        var urlParts = url.Split('/');
        if (patternParts.Length != urlParts.Length) return (false, new());

        var values = new Dictionary<string, string>();
        for (int i = 0; i < patternParts.Length; i++)
        {
            var pp = patternParts[i];
            if (pp.StartsWith("{") && pp.EndsWith("}"))
            {
                var param = pp.Trim('{', '}');
                var name = param.Split(':')[0];
                var constraint = param.Contains(':') ? param.Split(':')[1] : null;
                if (constraint == "int" && !int.TryParse(urlParts[i], out _))
                    return (false, new());
                values[name] = urlParts[i];
            }
            else if (pp != urlParts[i]) return (false, new());
        }
        return (true, values);
    }
}

// Query string helpers
static Dictionary<string, string> ParseQueryString(string qs)
{
    if (string.IsNullOrEmpty(qs) || qs == "?") return new();
    return qs.TrimStart('?').Split('&')
        .Select(p => p.Split('='))
        .Where(p => p.Length == 2)
        .ToDictionary(p => p[0], p => p[1]);
}

static int GetInt(Dictionary<string, string> d, string key, int def)
    => d.TryGetValue(key, out var v) && int.TryParse(v, out var r) ? r : def;

static string GetStr(Dictionary<string, string> d, string key, string def)
    => d.TryGetValue(key, out var v) ? v : def;

static string? GetStrOrNull(Dictionary<string, string> d, string key)
    => d.TryGetValue(key, out var v) ? v : null;
