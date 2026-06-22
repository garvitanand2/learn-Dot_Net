// Day 06 — Views & Razor: Console simulation of view rendering logic
// The real experience requires an MVC project. This simulates the C# logic inside views.
// Create a real project: dotnet new mvc -n Day06Demo

// ── EXAMPLE 1 — Razor Expression Logic Simulation ────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Simulating Razor Expressions ===");

var tasks = new List<TaskItem>
{
    new(1, "Buy groceries",    false, Priority.Low,      null),
    new(2, "Write unit tests", false, Priority.High,     DateTime.Today.AddDays(2)),
    new(3, "Deploy to staging",true,  Priority.Critical, DateTime.Today.AddDays(-1)),
    new(4, "Team meeting",     false, Priority.Medium,   DateTime.Today),
    new(5, "Code review",      true,  Priority.Medium,   DateTime.Today.AddDays(-3)),
};

// Simulate: @foreach (var task in Model) { ... }
Console.WriteLine("\nRendered task list (simulated HTML):");
Console.WriteLine("<ul>");
foreach (var task in tasks)
{
    string cssClass  = task.IsCompleted ? "text-decoration-line-through text-muted" : "";
    string badgeColor = task.Priority switch {
        Priority.Critical => "bg-danger",
        Priority.High     => "bg-warning text-dark",
        Priority.Medium   => "bg-primary",
        _                 => "bg-secondary"
    };
    string dueDateDisplay = task.DueDate?.ToString("MMM dd") ?? "No deadline";
    string status = task.IsCompleted ? "Done"
        : task.DueDate < DateTime.Today ? "Overdue" : "Pending";

    Console.WriteLine($"  <li class=\"{cssClass}\">");
    Console.WriteLine($"    [{task.Id}] {task.Title}");
    Console.WriteLine($"    <span class=\"badge {badgeColor}\">{task.Priority}</span>");
    Console.WriteLine($"    Due: {dueDateDisplay} | {status}");
    Console.WriteLine("  </li>");
}
Console.WriteLine("</ul>");

// ── EXAMPLE 2 — Tag Helper Simulation ────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Tag Helper URL Generation ===");

// Simulates what Tag Helpers do under the hood
void SimulateTagHelper(string controller, string action, object? routeValues = null)
{
    string baseUrl = $"/{controller.ToLower()}/{action.ToLower()}";
    if (routeValues != null)
    {
        var props = routeValues.GetType().GetProperties();
        var parts = props.Select(p => $"{p.Name.ToLower()}={p.GetValue(routeValues)}");
        baseUrl += "/" + string.Join("/", parts);
    }
    Console.WriteLine($"  asp-controller={controller} asp-action={action} → href=\"{baseUrl}\"");
}

SimulateTagHelper("Tasks", "Index");
SimulateTagHelper("Tasks", "Details", new { id = 5 });
SimulateTagHelper("Tasks", "Edit",    new { id = 3 });
SimulateTagHelper("Tasks", "Create");
SimulateTagHelper("Home",  "Privacy");

// ── EXAMPLE 3 — Layout Rendering Logic ───────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Layout + View Rendering ===");

string RenderLayout(string title, string bodyContent, string? scriptsSection = null)
{
    var sb = new System.Text.StringBuilder();
    sb.AppendLine("<!DOCTYPE html>");
    sb.AppendLine("<html>");
    sb.AppendLine($"<head><title>{title} — MyApp</title></head>");
    sb.AppendLine("<body>");
    sb.AppendLine("  <nav>[ Home | Tasks | Login ]</nav>");
    sb.AppendLine("  <main>");
    sb.AppendLine(bodyContent);     // ← @RenderBody()
    sb.AppendLine("  </main>");
    sb.AppendLine("  <footer>&copy; 2025 MyApp</footer>");
    if (scriptsSection != null)
        sb.AppendLine(scriptsSection); // ← @RenderSection("Scripts")
    sb.AppendLine("</body></html>");
    return sb.ToString();
}

// Simulate the Index view
string indexBody = @"
    <h1>My Tasks</h1>
    <a href='/tasks/create'>+ New Task</a>
    <table>
      <tr><td>Buy groceries</td><td>Pending</td></tr>
      <tr><td>Write tests</td><td>Done</td></tr>
    </table>";

string rendered = RenderLayout("Tasks", indexBody);
Console.WriteLine("--- Rendered HTML (truncated) ---");
Console.WriteLine(rendered[..Math.Min(500, rendered.Length)]);

// ── EXAMPLE 4 — ViewBag / TempData Simulation ─────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: ViewBag/TempData ===");

var viewBag = new Dictionary<string, object?>();
var tempData = new Dictionary<string, string?>();

// Controller sets these:
viewBag["Title"] = "Task Dashboard";
viewBag["PageNumber"] = 2;
viewBag["Priorities"] = new[] { "Low", "Medium", "High", "Critical" };
tempData["Success"] = "Task 'Buy groceries' deleted successfully!";

// View reads these:
Console.WriteLine($"Page title: {viewBag["Title"]}");
Console.WriteLine($"Page number: {viewBag["PageNumber"]}");
Console.WriteLine($"Priority options: {string.Join(", ", (string[])viewBag["Priorities"]!)}");
if (tempData["Success"] is string msg)
{
    Console.WriteLine($"Flash message: <div class='alert alert-success'>{msg}</div>");
    tempData["Success"] = null;  // consumed — won't appear on next request
}

// ── EXAMPLE 5 — Form Generation Simulation ────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Form HTML Generation ===");

var taskModel = new TaskItem(0, "New feature", false, Priority.Medium, DateTime.Today.AddDays(7));

Console.WriteLine("Simulated form HTML for TaskItem Create:");
Console.WriteLine(@"<form action=""/tasks"" method=""post"">
  <input type=""hidden"" name=""__RequestVerificationToken"" value=""CfDJ8..."" />

  <div class=""mb-3"">
    <label for=""Title"">Title</label>
    <input type=""text"" id=""Title"" name=""Title"" value="""" class=""form-control"" />
    <!-- asp-validation-for renders error here if validation fails -->
  </div>

  <div class=""mb-3"">
    <label for=""Priority"">Priority</label>
    <select id=""Priority"" name=""Priority"" class=""form-select"">
      <option value=""Low"">Low</option>
      <option value=""Medium"" selected>Medium</option>
      <option value=""High"">High</option>
      <option value=""Critical"">Critical</option>
    </select>
  </div>

  <div class=""mb-3"">
    <label for=""DueDate"">Due Date</label>
    <input type=""date"" id=""DueDate"" name=""DueDate"" class=""form-control"" />
  </div>

  <button type=""submit"" class=""btn btn-primary"">Create Task</button>
</form>");

Console.WriteLine("\n✓ Day 06 complete!");
Console.WriteLine("\nFor the real Razor experience:");
Console.WriteLine("  dotnet new mvc -n Day06Demo && cd Day06Demo");
Console.WriteLine("  Create Views/Tasks/Index.cshtml with the code from notes.md");

// ── Supporting Types ──────────────────────────────────────────────────────────
enum Priority { Low, Medium, High, Critical }
record TaskItem(int Id, string Title, bool IsCompleted, Priority Priority, DateTime? DueDate);
