# Day 06 — Real-World Context: Views & Razor in Production

## Tag Helpers vs Manual HTML — Why It Matters

The difference between using Tag Helpers and writing raw HTML is subtle but critical in production:

```razor
@* Manual HTML — WRONG in production *@
<a href="/tasks/edit/5">Edit</a>
@* Problem: if you rename the action or change routing, every link breaks silently *@

@* Tag Helper — CORRECT *@
<a asp-controller="Tasks" asp-action="Edit" asp-route-id="5">Edit</a>
@* If you rename the route, the link updates automatically — compile-time safety *@
```

In a large app with 100 links across 50 views, manual URLs become unmanageable. Tag Helpers also automatically apply the anti-forgery token to forms.

---

## Real Task Manager Index View

```razor
@model TaskIndexViewModel
@{
    ViewData["Title"] = "My Tasks";
}

@* Search + filter bar *@
<form method="get" class="row g-2 mb-3">
    <div class="col-auto">
        <input asp-for="SearchQuery" class="form-control" placeholder="Search tasks..." />
    </div>
    <div class="col-auto">
        <select asp-for="FilterStatus" asp-items="ViewBag.StatusOptions" class="form-select">
            <option value="">All</option>
        </select>
    </div>
    <div class="col-auto">
        <button type="submit" class="btn btn-secondary">Filter</button>
    </div>
</form>

@* Stats summary *@
<div class="row mb-3 text-center">
    <div class="col"><strong>@Model.TotalCount</strong> Total</div>
    <div class="col text-success"><strong>@Model.CompletedCount</strong> Done</div>
    <div class="col text-warning"><strong>@Model.PendingCount</strong> Pending</div>
    <div class="col text-danger"><strong>@Model.OverdueCount</strong> Overdue</div>
</div>

@* Task list *@
@foreach (var task in Model.Tasks) {
    <div class="card mb-2 @(task.IsOverdue ? "border-danger" : "")">
        <div class="card-body d-flex justify-content-between">
            <div>
                <h6 class="@(task.IsCompleted ? "text-decoration-line-through text-muted" : "")">
                    @task.Title
                </h6>
                <small class="text-muted">
                    Due: @(task.DueDate?.ToString("MMM dd") ?? "No deadline") |
                    Assigned to: @(task.AssignedTo?.FullName ?? "Unassigned")
                </small>
            </div>
            <div>
                <span class="badge @task.PriorityBadgeClass">@task.Priority</span>
                <a asp-action="Edit" asp-route-id="@task.Id" class="btn btn-sm btn-outline-secondary ms-2">Edit</a>
            </div>
        </div>
    </div>
}

@* Pagination *@
@if (Model.TotalPages > 1) {
    <nav>
        <ul class="pagination">
            @for (int i = 1; i <= Model.TotalPages; i++) {
                <li class="page-item @(i == Model.CurrentPage ? "active" : "")">
                    <a class="page-link" asp-action="Index" asp-route-page="@i">@i</a>
                </li>
            }
        </ul>
    </nav>
}
```

---

## Shared Validation Partial

Every create/edit form includes this at the bottom:

```razor
@section Scripts {
    @* This partial includes jQuery Validation scripts — auto-validates form on client side *@
    <partial name="_ValidationScriptsPartial" />
}
```

This renders inline in `_Layout.cshtml`'s `@RenderSection("Scripts")`. The result: form fields show red error messages *before* the form is submitted (no round-trip to server needed for basic validation).

---

## ViewComponent for Notification Badge

A notification badge in the nav bar needs to show unread count — but it's not part of the current page's model. This is exactly what ViewComponents are for (Day 12 preview):

```csharp
// Called in _Layout.cshtml:
@await Component.InvokeAsync("NotificationBadge")

// Renders the count from database without polluting every action method
```

---

## Why `@Html.AntiForgeryToken()` Matters

Every POST form needs the anti-forgery token. Without it:

```
Attacker's website has a hidden form:
<form action="https://yourapp.com/tasks/delete/5" method="post">
<input type="hidden" name="id" value="5">
</form>
<script>document.forms[0].submit();</script>

If victim visits attacker's page while logged in to yourapp.com,
the browser automatically sends the victim's session cookie with the POST.
The delete happens without the victim knowing!

With [ValidateAntiForgeryToken], the server requires a token that only
yourapp.com's forms can generate — the attacker's form fails.
```

This is Cross-Site Request Forgery (CSRF) — the anti-forgery token is the defense.

---

## Connecting to Future Days

- **Day 07:** `asp-validation-for` displays errors from Data Annotations — you need Day 07's annotations to make validation work
- **Day 10:** Forms with `asp-for` and `[ValidateAntiForgeryToken]` — model binding maps form fields to C# objects
- **Day 12:** Partial views and ViewComponents — more advanced view composition
- **Day 15:** The capstone uses everything from today: Layout, Tag Helpers, @foreach on the task list, TempData flash messages
