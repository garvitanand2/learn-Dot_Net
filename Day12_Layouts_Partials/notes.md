# Day 12 — Layouts, Partial Views & ViewComponents

**Time estimate:** 60–75 minutes  
**Daily goal:** Build reusable UI elements — shared layouts, partial views, and ViewComponents — to eliminate duplication across views.

---

## 1. Layouts — The Master Page

`_Layout.cshtml` is the shared outer shell. Every view renders inside it unless opted out.

```razor
@* Views/Shared/_Layout.cshtml *@
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <title>@ViewData["Title"] — TaskManager</title>
    <link rel="stylesheet" href="~/lib/bootstrap/css/bootstrap.min.css" />
    @RenderSection("Styles", required: false)  @* Optional styles slot *@
</head>
<body>
    <nav class="navbar navbar-expand-lg navbar-dark bg-primary">
        <div class="container">
            <a class="navbar-brand" asp-controller="Home" asp-action="Index">
                TaskManager
            </a>
            <div class="navbar-nav ms-auto">
                @if (User.Identity?.IsAuthenticated == true)
                {
                    <a class="nav-link text-white" asp-controller="Tasks" asp-action="Index">My Tasks</a>
                    @await Component.InvokeAsync("NotificationBadge")  @* ViewComponent *@
                    <a class="nav-link text-white" asp-controller="Account" asp-action="Logout">
                        @User.Identity.Name — Logout
                    </a>
                }
                else
                {
                    <a class="nav-link text-white" asp-controller="Account" asp-action="Login">Login</a>
                    <a class="nav-link text-white" asp-controller="Account" asp-action="Register">Register</a>
                }
            </div>
        </div>
    </nav>

    <main class="container mt-4">
        @* Flash message *@
        @if (TempData["Success"] is string msg)
        {
            <div class="alert alert-success alert-dismissible fade show">
                @msg
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        }

        @RenderBody()  @* Each view's content appears here *@
    </main>

    <footer class="footer mt-5 py-3 bg-light">
        <div class="container text-center text-muted">
            TaskManager &copy; @DateTime.Year
        </div>
    </footer>

    <script src="~/lib/bootstrap/js/bootstrap.bundle.min.js"></script>
    @RenderSection("Scripts", required: false)  @* Optional scripts slot *@
</body>
</html>
```

### Opt out of layout for a specific view:
```razor
@{
    Layout = null;  // no layout for this view (e.g., print page, API redirect)
}
```

### Use a different layout:
```razor
@{
    Layout = "_AdminLayout";  // uses Views/Shared/_AdminLayout.cshtml
}
```

---

## 2. _ViewStart.cshtml

Sets default layout for all views in a folder:

```razor
@* Views/_ViewStart.cshtml — applies to all views *@
@{
    Layout = "_Layout";
}

@* Views/Admin/_ViewStart.cshtml — admin views use a different layout *@
@{
    Layout = "_AdminLayout";
}
```

---

## 3. _ViewImports.cshtml

Import namespaces and Tag Helpers for all views:

```razor
@* Views/_ViewImports.cshtml *@
@using TaskManager.Models
@using TaskManager.ViewModels
@using Microsoft.AspNetCore.Identity
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, TaskManager  @* custom Tag Helpers *@
```

---

## 4. Sections

Sections let a view inject content into specific places in the layout:

```razor
@* Layout defines the slot *@
@RenderSection("Scripts", required: false)

@* View fills the slot *@
@section Scripts {
    <script src="~/js/tasks.js"></script>
    <script>
        // Page-specific initialization
        document.addEventListener('DOMContentLoaded', () => initTaskList());
    </script>
}

@section Styles {
    <link rel="stylesheet" href="~/css/tasks.css" />
    <style>
        .task-card { border-left: 4px solid var(--bs-primary); }
    </style>
}
```

---

## 5. Partial Views

A partial view is a reusable fragment of HTML. It's a `.cshtml` file that has no layout of its own.

```csharp
// Create Views/Shared/_TaskCard.cshtml
```

```razor
@* Views/Shared/_TaskCard.cshtml *@
@model TaskItem

<div class="card mb-3 @(Model.IsCompleted ? "opacity-50" : "")">
    <div class="card-body">
        <div class="d-flex justify-content-between">
            <h6 class="card-title @(Model.IsCompleted ? "text-decoration-line-through" : "")">
                @Model.Title
            </h6>
            <span class="badge bg-@(Model.Priority >= 4 ? "danger" : Model.Priority == 3 ? "warning" : "secondary")">
                P@Model.Priority
            </span>
        </div>
        @if (Model.DueDate.HasValue)
        {
            <small class="text-muted">Due: @Model.DueDate.Value.ToString("MMM dd")</small>
        }
        <div class="mt-2">
            <a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-sm btn-outline-primary">Edit</a>
            <form asp-action="Delete" asp-route-id="@Model.Id" method="post" class="d-inline">
                @Html.AntiForgeryToken()
                <button type="submit" class="btn btn-sm btn-outline-danger">Delete</button>
            </form>
        </div>
    </div>
</div>
```

```razor
@* Use the partial view — 3 ways *@

@* Option 1: Tag Helper (preferred) *@
<partial name="_TaskCard" model="task" />

@* Option 2: HTML Helper (older style) *@
@Html.Partial("_TaskCard", task)

@* Option 3: Async (use for complex partials) *@
@await Html.PartialAsync("_TaskCard", task)
```

### Pass additional data with ViewDataDictionary:
```razor
<partial name="_TaskCard" model="task"
         view-data='@(new ViewDataDictionary(ViewData) { { "ShowActions", true }, { "ShowCategory", true } })' />
```

```razor
@* Inside _TaskCard.cshtml *@
@if ((bool)(ViewData["ShowActions"] ?? false)) {
    @* Show edit/delete buttons *@
}
```

---

## 6. ViewComponents

ViewComponents are for reusable UI that needs server-side data (database query). Unlike partials, they have their own C# class with logic.

**Use ViewComponent when:** you need to run a DB query or business logic to populate the UI element (nav badge with unread count, cart total, recommended items).

**Use Partial when:** you just want to reuse HTML markup with data already in the model.

```csharp
// ViewComponents/TaskSummaryViewComponent.cs
public class TaskSummaryViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public TaskSummaryViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync(string userId)
    {
        var stats = new TaskStats
        {
            Total     = await _db.Tasks.CountAsync(t => t.UserId == userId),
            Completed = await _db.Tasks.CountAsync(t => t.UserId == userId && t.IsCompleted),
            Overdue   = await _db.Tasks.CountAsync(t => t.UserId == userId && !t.IsCompleted && t.DueDate < DateTime.Today)
        };
        return View(stats);  // looks for Views/Shared/Components/TaskSummary/Default.cshtml
    }
}

public record TaskStats(int Total, int Completed, int Overdue);
```

```razor
@* Views/Shared/Components/TaskSummary/Default.cshtml *@
@model TaskStats

<div class="task-stats d-flex gap-3">
    <span class="badge bg-primary">@Model.Total Total</span>
    <span class="badge bg-success">@Model.Completed Done</span>
    @if (Model.Overdue > 0) {
        <span class="badge bg-danger">@Model.Overdue Overdue!</span>
    }
</div>
```

```razor
@* Invoke from any view *@
@{
    var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
}
@await Component.InvokeAsync("TaskSummary", new { userId = userId })
```

---

## Key Takeaways

- `_Layout.cshtml` is the master template — every view renders inside it via `@RenderBody()`
- `@RenderSection("Name", required: false)` creates slots that views can optionally fill
- Partial views share HTML fragments; use `<partial name="_Name" model="obj" />`
- ViewComponents have their own class with business logic — use when the partial needs its own database query
- `_ViewStart.cshtml` sets the default layout; `_ViewImports.cshtml` adds global `@using` and `@addTagHelper`
- Name partial views with a `_` prefix by convention (not enforced, just idiomatic)

---

**Tomorrow Preview:** Day 13 introduces Web APIs — `[ApiController]`, returning JSON, designing REST endpoints, and testing with Swagger.
