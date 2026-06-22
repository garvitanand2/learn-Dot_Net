// Day 12 — Layouts, Partials & ViewComponents: Console Simulation
// Real layouts require an MVC project. This shows the code patterns.

// ── EXAMPLE 1 — Layout Rendering Simulation ───────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Layout Rendering Pipeline ===\n");

var layoutEngine = new FakeLayoutEngine();

// Simulate rendering Tasks/Index.cshtml inside _Layout.cshtml
string indexViewContent = @"
<h1>My Tasks</h1>
<div class=""task-list"">
  <div class=""task-card"">Buy groceries (P1)</div>
  <div class=""task-card"">Write unit tests (P4)</div>
</div>";

string indexScripts = @"<script src=""/js/tasks.js""></script>";

string fullPage = layoutEngine.Render(
    title: "My Tasks",
    bodyContent: indexViewContent,
    scriptsSection: indexScripts,
    isAuthenticated: true,
    userName: "alice@company.com"
);

Console.WriteLine("Full rendered HTML (truncated):");
Console.WriteLine(fullPage[..Math.Min(800, fullPage.Length)]);
Console.WriteLine("...");

// ── EXAMPLE 2 — Partial View Patterns ────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Partial View Rendering ===\n");

var tasks = new[]
{
    new TaskItem(1, "Buy groceries",    false, 1, null),
    new TaskItem(2, "Write unit tests", false, 4, DateTime.Today.AddDays(-1)),
    new TaskItem(3, "Deploy app",       true,  5, DateTime.Today),
};

Console.WriteLine("Rendering task list using _TaskCard partial:\n");
Console.WriteLine("<div class=\"task-list\">");
foreach (var task in tasks)
{
    string cardHtml = RenderTaskCardPartial(task);
    Console.WriteLine(cardHtml);
}
Console.WriteLine("</div>");

// ── EXAMPLE 3 — ViewComponent Pattern ────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: ViewComponent ===\n");

// The ViewComponent runs its own "query"
var allTasks = tasks.ToList();
var stats = new TaskStats(
    Total:     allTasks.Count,
    Completed: allTasks.Count(t => t.IsCompleted),
    Overdue:   allTasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today)
);

Console.WriteLine("@await Component.InvokeAsync(\"TaskSummary\", new { userId })");
Console.WriteLine("→ Renders:");
Console.WriteLine(RenderTaskSummaryComponent(stats));

// ── EXAMPLE 4 — Sections ──────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Layout Sections ===\n");

Console.WriteLine("_Layout.cshtml defines slots:");
Console.WriteLine("  @RenderSection(\"Styles\", required: false)   ← in <head>");
Console.WriteLine("  @RenderBody()                                 ← in <main>");
Console.WriteLine("  @RenderSection(\"Scripts\", required: false)  ← before </body>");

Console.WriteLine("\nViews/Tasks/Create.cshtml fills slots:");
Console.WriteLine("  @section Styles { <link href=\"/css/form.css\" /> }");
Console.WriteLine("  [... page body content ...]");
Console.WriteLine("  @section Scripts { <partial name=\"_ValidationScriptsPartial\" /> }");

Console.WriteLine("\nResult: Layout assembles them in the right order:");
Console.WriteLine("  1. <head> + section Styles");
Console.WriteLine("  2. <nav> + flash messages + @RenderBody()");
Console.WriteLine("  3. <footer> + section Scripts");

// ── EXAMPLE 5 — ViewData in Partials ──────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: ViewData in Partial Views ===\n");

Console.WriteLine("Calling partial with extra data:");
Console.WriteLine("  <partial name=\"_TaskCard\" model=\"task\"");
Console.WriteLine("           view-data='@(new ViewDataDictionary(ViewData)");
Console.WriteLine("               {{ \"ShowActions\", true }, { \"IsAdmin\", User.IsInRole(\"Admin\") }})' />");

Console.WriteLine("\nInside _TaskCard.cshtml:");
Console.WriteLine("  @if ((bool)(ViewData[\"ShowActions\"] ?? false)) {");
Console.WriteLine("    @* Edit/Delete buttons *@");
Console.WriteLine("  }");
Console.WriteLine("  @if ((bool)(ViewData[\"IsAdmin\"] ?? false)) {");
Console.WriteLine("    @* Admin-only info *@");
Console.WriteLine("  }");

Console.WriteLine("\n✓ Day 12 complete!");
Console.WriteLine("For real views, create .cshtml files in your MVC project.");

// ── Supporting Types & Helpers ────────────────────────────────────────────────
record TaskItem(int Id, string Title, bool IsCompleted, int Priority, DateTime? DueDate);
record TaskStats(int Total, int Completed, int Overdue);

static string RenderTaskCardPartial(TaskItem task)
{
    string lineThrough = task.IsCompleted ? " text-decoration-line-through" : "";
    string badgeColor  = task.Priority >= 4 ? "danger" : task.Priority == 3 ? "warning text-dark" : "secondary";
    string dueDate     = task.DueDate.HasValue ? $"Due: {task.DueDate.Value:MMM dd}" : "";
    bool isOverdue     = task.DueDate.HasValue && task.DueDate < DateTime.Today && !task.IsCompleted;

    return $@"  <div class=""card mb-2{(isOverdue ? " border-danger" : "")}"">
    <div class=""card-body d-flex justify-content-between"">
      <div>
        <h6 class=""mb-0{lineThrough}"">{task.Title}</h6>
        {(dueDate != "" ? $"<small class=\"{(isOverdue ? "text-danger fw-bold" : "text-muted")}\">{dueDate}{(isOverdue ? " OVERDUE" : "")}</small>" : "")}
      </div>
      <span class=""badge bg-{badgeColor}"">P{task.Priority}</span>
    </div>
  </div>";
}

static string RenderTaskSummaryComponent(TaskStats stats)
{
    return $@"<div class=""d-flex gap-2"">
  <span class=""badge bg-primary"">{stats.Total} Total</span>
  <span class=""badge bg-success"">{stats.Completed} Done</span>
  {(stats.Overdue > 0 ? $"<span class=\"badge bg-danger\">{stats.Overdue} Overdue!</span>" : "")}
</div>";
}

class FakeLayoutEngine
{
    public string Render(string title, string bodyContent, string? scriptsSection, bool isAuthenticated, string? userName)
    {
        string navLinks = isAuthenticated
            ? $@"<a class=""nav-link"">My Tasks</a>
               <span class=""badge bg-danger"">3</span>  <!-- notification badge (ViewComponent) -->
               <a class=""nav-link"">{userName} | Logout</a>"
            : @"<a class=""nav-link"">Login</a>
               <a class=""nav-link"">Register</a>";

        return $@"<!DOCTYPE html>
<html>
<head>
  <title>{title} — TaskManager</title>
  <link rel=""stylesheet"" href=""/lib/bootstrap/css/bootstrap.min.css"" />
  <!-- @RenderSection(""Styles"") would go here -->
</head>
<body>
<nav class=""navbar navbar-dark bg-primary"">
  <a class=""navbar-brand"">TaskManager</a>
  {navLinks}
</nav>
<main class=""container mt-4"">
{bodyContent}
</main>
<footer>&copy; {DateTime.Year} TaskManager</footer>
<script src=""/lib/bootstrap/js/bootstrap.bundle.min.js""></script>
{scriptsSection ?? ""}
</body>
</html>";
    }
}
