// Day 10 — Forms & Model Binding: Console Simulation
// Simulates the model binding process. Real binding happens in an MVC project.

// ── EXAMPLE 1 — Model Binding Simulation ─────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Model Binding Simulation ===\n");

// Simulate POST form data (what the browser sends)
var formData1 = new Dictionary<string, string>
{
    ["Title"]       = "Buy groceries",
    ["Priority"]    = "2",
    ["IsCompleted"] = "false",
    ["DueDate"]     = "2025-12-31",
    ["CategoryId"]  = "3"
};

var formData2 = new Dictionary<string, string>
{
    ["Title"]       = "",       // missing required field
    ["Priority"]    = "99",    // out of range
    ["IsCompleted"] = "notabool",
    ["DueDate"]     = "invalid-date",
};

Console.WriteLine("Form data 1 binding:");
var task1 = Bind<TaskItem>(formData1);
Console.WriteLine($"  Title: {task1.Title}");
Console.WriteLine($"  Priority: {task1.Priority}");
Console.WriteLine($"  IsCompleted: {task1.IsCompleted}");
Console.WriteLine($"  DueDate: {task1.DueDate?.ToString("yyyy-MM-dd") ?? "null"}");
Console.WriteLine($"  CategoryId: {task1.CategoryId}");

Console.WriteLine("\nForm data 2 binding (with errors):");
var (task2, errors) = BindWithValidation<TaskItem>(formData2);
Console.WriteLine($"  Binding errors: {errors.Count}");
foreach (var (field, msg) in errors)
    Console.WriteLine($"  [{field}]: {msg}");

// ── EXAMPLE 2 — Anti-Forgery Token Simulation ────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Anti-Forgery Token ===");

string GenerateToken(string sessionId)
{
    using var hmac = new System.Security.Cryptography.HMACSHA256(
        System.Text.Encoding.UTF8.GetBytes("secret-key"));
    var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(sessionId + DateTime.Today));
    return Convert.ToBase64String(hash)[..20]; // truncate for display
}

bool ValidateToken(string token, string sessionId) => token == GenerateToken(sessionId);

string session = "user-alice-session-xyz";
string validToken = GenerateToken(session);
string fakeToken = "CfDJ8attackertoken";

Console.WriteLine($"Generated token: {validToken}");
Console.WriteLine($"Valid token validates: {ValidateToken(validToken, session)}");
Console.WriteLine($"Fake token validates: {ValidateToken(fakeToken, session)}");
Console.WriteLine("\nWithout [ValidateAntiForgeryToken]:");
Console.WriteLine("  Attacker's site can submit forms using victim's session cookie");
Console.WriteLine("With [ValidateAntiForgeryToken]:");
Console.WriteLine("  Server rejects request — attacker can't forge the token");

// ── EXAMPLE 3 — TempData Simulation ──────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: TempData vs ViewBag ===");

var tempData = new Dictionary<string, string?>();
var viewBag = new Dictionary<string, object?>();

// Simulate: POST Create action
Console.WriteLine("\n[POST /tasks] Create action runs:");
tempData["Success"] = "Task 'Buy groceries' created!";
Console.WriteLine("  TempData['Success'] SET");
Console.WriteLine("  → Redirect to GET /tasks");

// Simulate: GET Index action (after redirect)
Console.WriteLine("\n[GET /tasks] Index action runs:");
if (tempData["Success"] is string msg)
{
    Console.WriteLine($"  TempData found: '{msg}' → showing alert");
    tempData["Success"] = null;  // consumed
}
viewBag["Title"] = "Task List";
Console.WriteLine($"  ViewBag.Title = '{viewBag["Title"]}'");

// Simulate: GET Index action (second request — TempData is gone)
Console.WriteLine("\n[GET /tasks] Second request:");
Console.WriteLine($"  TempData['Success']: {(tempData.ContainsKey("Success") && tempData["Success"] != null ? tempData["Success"] : "null (consumed)")}");
Console.WriteLine($"  ViewBag.Title: null (dies per request)");

// ── EXAMPLE 4 — Binding Sources ──────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Binding from Different Sources ===");

// Simulating: GET /tasks/5?sort=date&filter=pending
// with header: X-API-Version: 2
var urlRequest = new
{
    RouteParams  = new Dictionary<string, string> { ["id"] = "5" },
    QueryParams  = new Dictionary<string, string> { ["sort"] = "date", ["filter"] = "pending" },
    Headers      = new Dictionary<string, string> { ["X-API-Version"] = "2" },
    FormData     = new Dictionary<string, string>(),
};

int id            = int.Parse(urlRequest.RouteParams["id"]);    // [FromRoute]
string? sort      = urlRequest.QueryParams.GetValueOrDefault("sort");  // [FromQuery]
string? filter    = urlRequest.QueryParams.GetValueOrDefault("filter");
string? apiVersion = urlRequest.Headers.GetValueOrDefault("X-API-Version"); // [FromHeader]

Console.WriteLine($"Route param    id={id}");
Console.WriteLine($"Query param    sort={sort}, filter={filter}");
Console.WriteLine($"Header         X-API-Version={apiVersion}");

// ── EXAMPLE 5 — [Bind] Whitelist vs Overposting ────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Overposting Attack Prevention ===");

var maliciousPost = new Dictionary<string, string>
{
    ["Title"]       = "My task",
    ["Priority"]    = "2",
    ["UserId"]      = "admin-user-id",    // attacker tries to escalate
    ["IsDeleted"]   = "false",            // attacker unhides deleted items
    ["CreatedAt"]   = "2020-01-01",       // attacker backdates
};

// Without [Bind] — dangerous
var dangerousTask = Bind<TaskItemFull>(maliciousPost);
Console.WriteLine("Without [Bind] — attacker can set:");
Console.WriteLine($"  UserId: {dangerousTask.UserId}");
Console.WriteLine($"  IsDeleted: {dangerousTask.IsDeleted}");
Console.WriteLine($"  CreatedAt: {dangerousTask.CreatedAt:yyyy-MM-dd}");

// With [Bind("Title,Priority")] — safe
var safeBound = new TaskItem
{
    Title    = maliciousPost.GetValueOrDefault("Title") ?? "",
    Priority = int.TryParse(maliciousPost.GetValueOrDefault("Priority"), out int p) ? p : 1,
    // UserId, IsDeleted, CreatedAt NOT bound — ignored
};
Console.WriteLine("\nWith [Bind(\"Title,Priority\")] — attacker can NOT set:");
Console.WriteLine($"  Title: {safeBound.Title} (bound)");
Console.WriteLine($"  Priority: {safeBound.Priority} (bound)");
Console.WriteLine("  UserId: (ignored — not in Bind list)");

Console.WriteLine("\n✓ Day 10 complete!");

// ── Helpers ───────────────────────────────────────────────────────────────────
static T Bind<T>(Dictionary<string, string> form) where T : new()
{
    var obj = new T();
    foreach (var prop in typeof(T).GetProperties())
    {
        if (!form.TryGetValue(prop.Name, out var raw)) continue;
        try
        {
            if (prop.PropertyType == typeof(string))              prop.SetValue(obj, raw);
            else if (prop.PropertyType == typeof(int))            prop.SetValue(obj, int.Parse(raw));
            else if (prop.PropertyType == typeof(int?))           prop.SetValue(obj, int.TryParse(raw, out int i) ? (int?)i : null);
            else if (prop.PropertyType == typeof(bool))           prop.SetValue(obj, bool.Parse(raw));
            else if (prop.PropertyType == typeof(DateTime?))      prop.SetValue(obj, DateTime.TryParse(raw, out var d) ? (DateTime?)d : null);
            else if (prop.PropertyType == typeof(DateTime))       prop.SetValue(obj, DateTime.Parse(raw));
        }
        catch { }
    }
    return obj;
}

static (T, Dictionary<string, string>) BindWithValidation<T>(Dictionary<string, string> form) where T : new()
{
    var errors = new Dictionary<string, string>();
    var obj = Bind<T>(form);
    // Simple validation simulation
    if (form.TryGetValue("Title", out var title) && string.IsNullOrWhiteSpace(title))
        errors["Title"] = "Title is required";
    if (form.TryGetValue("Priority", out var pri) && (!int.TryParse(pri, out int p) || p < 1 || p > 5))
        errors["Priority"] = "Priority must be 1–5";
    return (obj, errors);
}

// Model classes
class TaskItem { public string Title { get; set; } = ""; public int Priority { get; set; } public bool IsCompleted { get; set; } public DateTime? DueDate { get; set; } public int? CategoryId { get; set; } }
class TaskItemFull { public string Title { get; set; } = ""; public int Priority { get; set; } public string UserId { get; set; } = ""; public bool IsDeleted { get; set; } public DateTime CreatedAt { get; set; } }
