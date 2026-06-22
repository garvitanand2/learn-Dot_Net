# Day 06 — Views & Razor Syntax

**Time estimate:** 60–75 minutes  
**Daily goal:** Write `.cshtml` views that receive model data and render dynamic HTML using Razor syntax and Tag Helpers.

---

## What is Razor?

Razor is a templating engine for `.cshtml` files. It blends C# code directly into HTML using `@` as the escape character. The server runs the C# and produces plain HTML that the browser receives.

> **Analogy:** Razor is like a mail merge — you write a template letter with placeholders (`@Model.Name`), and the server fills in the blanks for each user before sending.

---

## The `@model` Directive

The first line of a view declares what type of data it expects:

```razor
@model IEnumerable<TaskItem>
```

Without this, `@Model` would be untyped (`dynamic`). With it, you get full IntelliSense and compile-time checking.

```razor
@* Single object *@
@model TaskItem

@* List of objects *@
@model IEnumerable<TaskItem>
@model List<TaskItem>

@* Custom ViewModel *@
@model TaskIndexViewModel
```

---

## Razor Expressions

```razor
@* Inline expression — outputs the value *@
<p>Hello, @Model.Name!</p>

@* Expression with parentheses for complex expressions *@
<p>Total: @(Model.Count() * Model.UnitPrice)</p>

@* Format a value *@
<p>Price: @Model.Price.ToString("C")</p>
<p>Date: @Model.CreatedAt.ToString("MMM dd, yyyy")</p>

@* Conditional expression *@
<span class="badge @(Model.IsCompleted ? "bg-success" : "bg-warning")">
    @(Model.IsCompleted ? "Done" : "Pending")
</span>

@* Null-safe *@
<p>@(Model.AssignedTo?.Name ?? "Unassigned")</p>
```

---

## Razor Code Blocks

```razor
@* Block of C# code (no output) *@
@{
    var title = "Task List";
    var count = Model.Count();
    ViewData["Title"] = title;
}

<h1>@title (@count tasks)</h1>
```

---

## @if / @foreach / @for

```razor
@* if/else *@
@if (Model.Any())
{
    <p>Found @Model.Count() tasks.</p>
}
else
{
    <p class="text-muted">No tasks yet. <a asp-action="Create">Create one!</a></p>
}

@* foreach over model *@
<ul>
@foreach (var task in Model)
{
    <li class="@(task.IsCompleted ? "text-decoration-line-through" : "")">
        @task.Title
        — Due: @(task.DueDate?.ToString("MMM dd") ?? "No deadline")
    </li>
}
</ul>

@* for loop (when you need the index) *@
<ol>
@for (int i = 0; i < Model.Count(); i++)
{
    <li>@(i + 1). @Model.ElementAt(i).Title</li>
}
</ol>
```

---

## Tag Helpers

Tag Helpers extend HTML elements with server-side functionality. They look like HTML attributes but start with `asp-`.

```razor
@* Link to a controller action *@
<a asp-controller="Tasks" asp-action="Details" asp-route-id="@task.Id">View</a>
@* Renders: <a href="/tasks/5">View</a> *@

@* Form pointing to an action *@
<form asp-action="Create" asp-controller="Tasks" method="post">
    @Html.AntiForgeryToken()

    @* Input bound to model property — uses model's name and value *@
    <input asp-for="Title" class="form-control" />
    @* Renders: <input type="text" id="Title" name="Title" value="..." /> *@

    @* Validation error message for a property *@
    <span asp-validation-for="Title" class="text-danger"></span>

    @* Select dropdown *@
    <select asp-for="Priority" asp-items="ViewBag.Priorities" class="form-select"></select>

    @* Label — uses [Display] annotation if set *@
    <label asp-for="Title"></label>

    <button type="submit" class="btn btn-primary">Save</button>
</form>

@* Image with static path *@
<img asp-append-version="true" src="~/images/logo.png" />
@* Adds ?v=hash to bust cache automatically *@
```

---

## ViewData, ViewBag, and TempData

```csharp
// In the controller
ViewData["Title"] = "Task List";     // dictionary-based, needs casting in view
ViewBag.PageNumber = 1;              // dynamic property, no casting needed
TempData["Message"] = "Saved!";     // survives one redirect
```

```razor
@* In the view *@
@{
    ViewData["Title"] = "Tasks";    // can also set in view
}

<title>@ViewData["Title"]</title>

@if (TempData["Message"] is string msg) {
    <div class="alert alert-success">@msg</div>
}

<p>Page @ViewBag.PageNumber</p>
```

---

## _Layout.cshtml — The Master Page

`Views/Shared/_Layout.cshtml` is rendered around every view:

```razor
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <title>@ViewData["Title"] — My App</title>
    <link rel="stylesheet" href="~/lib/bootstrap/css/bootstrap.min.css" />
    @* Inject page-specific styles here *@
    @RenderSection("Styles", required: false)
</head>
<body>
    <nav class="navbar navbar-dark bg-dark">
        <a class="navbar-brand" asp-controller="Home" asp-action="Index">MyApp</a>
        <a class="nav-link text-white" asp-controller="Tasks" asp-action="Index">Tasks</a>
    </nav>

    <main class="container mt-4">
        @* Each view's content appears here *@
        @RenderBody()
    </main>

    <footer class="bg-light text-center p-3 mt-5">
        &copy; 2025 MyApp
    </footer>

    <script src="~/lib/bootstrap/js/bootstrap.bundle.min.js"></script>
    @* Inject page-specific scripts here *@
    @RenderSection("Scripts", required: false)
</body>
</html>
```

```razor
@* In any view — inject content into sections *@
@section Scripts {
    <script>
        console.log("Page-specific JS");
    </script>
}
```

---

## A Complete Index View

```razor
@model IEnumerable<TaskItem>

@{
    ViewData["Title"] = "My Tasks";
}

<div class="d-flex justify-content-between mb-3">
    <h1>Tasks</h1>
    <a asp-action="Create" class="btn btn-primary">+ New Task</a>
</div>

@if (TempData["Success"] is string msg) {
    <div class="alert alert-success alert-dismissible">@msg</div>
}

@if (!Model.Any()) {
    <p class="text-muted">No tasks yet.</p>
} else {
    <table class="table">
        <thead>
            <tr>
                <th>Title</th>
                <th>Priority</th>
                <th>Due Date</th>
                <th>Status</th>
                <th></th>
            </tr>
        </thead>
        <tbody>
            @foreach (var task in Model)
            {
                <tr class="@(task.IsCompleted ? "table-success" : "")">
                    <td>@task.Title</td>
                    <td><span class="badge bg-secondary">@task.Priority</span></td>
                    <td>@(task.DueDate?.ToString("MMM dd") ?? "—")</td>
                    <td>@(task.IsCompleted ? "Done" : "Pending")</td>
                    <td>
                        <a asp-action="Edit" asp-route-id="@task.Id" class="btn btn-sm btn-outline-primary">Edit</a>
                        <form asp-action="Delete" asp-route-id="@task.Id" method="post" class="d-inline">
                            @Html.AntiForgeryToken()
                            <button type="submit" class="btn btn-sm btn-outline-danger"
                                    onclick="return confirm('Delete this task?')">Delete</button>
                        </form>
                    </td>
                </tr>
            }
        </tbody>
    </table>
}
```

---

## Key Takeaways

- `@` escapes into C# — `@Model.Name` outputs a value, `@{ ... }` is a code block
- `@model TypeName` gives you IntelliSense and compile-time type checking
- Tag Helpers (`asp-action`, `asp-for`) generate correct HTML attributes — use them over raw `<a href="...">` strings
- `@RenderBody()` in the layout is where each view's content appears
- `@RenderSection("Scripts", required: false)` lets views inject page-specific JS/CSS
- Use `@Html.AntiForgeryToken()` in every POST form (pairs with `[ValidateAntiForgeryToken]` on controller)

---

**Tomorrow Preview:** Day 07 covers Data Annotations and ViewModels — how to add validation rules to model properties and the difference between your database model and the data you show in views.
