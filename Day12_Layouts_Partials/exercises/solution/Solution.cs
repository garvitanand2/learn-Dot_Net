// Day 12 — Layouts, Partials & ViewComponents Solutions (Code Reference)

Console.WriteLine("── Day 12 Solutions: Layouts, Partials & ViewComponents ──\n");

Console.WriteLine(@"
// ── SOLUTION 2 — Task Card Partial ───────────────────────────────────────────

// Views/Shared/_TaskCard.cshtml
@model TaskItem
@{
    bool showActions = (bool)(ViewData[""ShowActions""] ?? true);
    string? categoryName = (string?)ViewData[""CategoryName""];
}

<div class=""card mb-3 @(Model.IsCompleted ? ""opacity-75"" : """") @(Model.IsOverdue ? ""border-danger"" : """")"">
    <div class=""card-body"">
        <div class=""d-flex justify-content-between align-items-start"">
            <h6 class=""card-title @(Model.IsCompleted ? ""text-decoration-line-through text-muted"" : """")"">
                <a asp-action=""Details"" asp-route-id=""@Model.Id"" class=""text-decoration-none"">
                    @Model.Title
                </a>
            </h6>
            <span class=""badge @(Model.Priority >= 4 ? ""bg-danger"" : Model.Priority == 3 ? ""bg-warning text-dark"" : ""bg-secondary"") ms-2"">
                P@Model.Priority
            </span>
        </div>

        @if (categoryName != null) {
            <span class=""badge bg-light text-dark border"">@categoryName</span>
        }

        @if (Model.DueDate.HasValue) {
            <div class=""mt-1"">
                <small class=""@(Model.IsOverdue ? ""text-danger fw-bold"" : ""text-muted"")"">
                    @(Model.IsOverdue ? ""OVERDUE: "" : ""Due: "")@Model.DueDate.Value.ToString(""MMM dd"")
                </small>
            </div>
        }

        @if (showActions) {
            <div class=""mt-2 d-flex gap-1"">
                <a asp-action=""Edit"" asp-route-id=""@Model.Id"" class=""btn btn-sm btn-outline-primary"">Edit</a>
                <form asp-action=""Delete"" asp-route-id=""@Model.Id"" method=""post"" class=""d-inline"">
                    @Html.AntiForgeryToken()
                    <button type=""submit"" class=""btn btn-sm btn-outline-danger"" onclick=""return confirm('Delete?')"">Delete</button>
                </form>
            </div>
        }
    </div>
</div>

// Usage in Views/Tasks/Index.cshtml:
<div class=""row"">
@foreach (var task in Model) {
    <div class=""col-md-6 col-lg-4"">
        <partial name=""_TaskCard"" model=""task"" view-data=""@(new ViewDataDictionary(ViewData)
            {{ ""ShowActions"", true }, { ""CategoryName"", task.Category?.Name }})"" />
    </div>
}
</div>

// ── SOLUTION 3 — CategoryStats ViewComponent ──────────────────────────────────

// ViewComponents/CategoryStatsViewComponent.cs
public class CategoryStatsViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    public CategoryStatsViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var categories = await _db.Categories.Include(c => c.Tasks).ToListAsync();
        var stats = categories.Select(c => new CategoryStatItem {
            Name = c.Name,
            Total = c.Tasks.Count,
            Completed = c.Tasks.Count(t => t.IsCompleted),
            Percentage = c.Tasks.Count > 0 ? (int)(c.Tasks.Count(t => t.IsCompleted) * 100.0 / c.Tasks.Count) : 0
        }).ToList();
        return View(stats);
    }
}

public record CategoryStatItem { public string Name { get; init; } = """"; public int Total { get; init; } public int Completed { get; init; } public int Percentage { get; init; } }

// Views/Shared/Components/CategoryStats/Default.cshtml
@model IEnumerable<CategoryStatItem>
<div class=""card mb-3"">
    <div class=""card-header"">Categories</div>
    <ul class=""list-group list-group-flush"">
    @foreach (var cat in Model) {
        <li class=""list-group-item d-flex justify-content-between align-items-center"">
            @cat.Name
            <div class=""text-end"">
                <span class=""badge bg-primary"">@cat.Total</span>
                <div class=""progress mt-1"" style=""width:60px;height:4px"">
                    <div class=""progress-bar"" style=""width:@cat.Percentage%""></div>
                </div>
            </div>
        </li>
    }
    </ul>
</div>

// ── SOLUTION 4 — Breadcrumb System ────────────────────────────────────────────

// Views/Shared/_Breadcrumb.cshtml
@if (ViewData[""Breadcrumbs""] is IEnumerable<(string Label, string? Url)> crumbs) {
    <nav aria-label=""breadcrumb"">
        <ol class=""breadcrumb"">
        @foreach (var (label, url) in crumbs) {
            if (url == null) {
                <li class=""breadcrumb-item active"">@label</li>
            } else {
                <li class=""breadcrumb-item""><a href=""@url"">@label</a></li>
            }
        }
        </ol>
    </nav>
}

// In _Layout.cshtml (after <main class=""container mt-4"">):
<partial name=""_Breadcrumb"" />

// In TasksController.Create():
ViewData[""Breadcrumbs""] = new[] { (""Home"", ""/""), (""Tasks"", ""/tasks""), (""Create Task"", (string?)null) };

// ── SOLUTION 5 — RecentActivity ViewComponent ──────────────────────────────────

// ViewComponents/RecentActivityViewComponent.cs
public class RecentActivityViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    public RecentActivityViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        bool isAdmin = UserClaimsPrincipal.IsInRole(""Admin"");
        string? userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

        IQueryable<TaskItem> query = _db.Tasks.Include(t => t.User).OrderByDescending(t => t.CreatedAt);
        if (!isAdmin && userId != null) query = query.Where(t => t.UserId == userId);

        var recent = await query.Take(isAdmin ? 10 : 5).ToListAsync();
        ViewBag.IsAdmin = isAdmin;
        return View(recent);
    }
}
");

Console.WriteLine("\n✓ All Day 12 exercises complete!");
Console.WriteLine("Copy the code into your MVC project views and classes.");
