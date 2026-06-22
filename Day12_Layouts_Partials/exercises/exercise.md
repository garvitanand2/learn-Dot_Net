# Day 12 Exercises — Layouts, Partials & ViewComponents

---

## Exercise 1 — Enhance _Layout.cshtml

**Task:** Update your app's `_Layout.cshtml` with:
1. Bootstrap responsive navbar with a hamburger menu for mobile
2. Active class on the current page's nav link:
   ```razor
   @{
       string controller = ViewContext.RouteData.Values["controller"]?.ToString() ?? "";
   }
   <a class="nav-link @(controller == "Tasks" ? "active" : "")" ...>Tasks</a>
   ```
3. A flash message area that handles both "Success" (green) and "Error" (red) TempData
4. Breadcrumb trail using `ViewData["Breadcrumbs"]`
5. Footer with current year (not hardcoded)

---

## Exercise 2 — Task Card Partial

**Task:** Create `Views/Shared/_TaskCard.cshtml` that shows one task as a Bootstrap card:
- Task title (strikethrough if completed)
- Priority badge (color-coded: danger=P4-5, warning=P3, secondary=P1-2)
- Category name (if set)
- Due date (red if overdue, grey if not)
- Edit and Delete buttons (only if `ViewData["ShowActions"]` is true)

Use it in `Tasks/Index.cshtml` in a card grid layout instead of a table.

---

## Exercise 3 — Category Stats Sidebar

**Task:** Create a `CategoryStatsViewComponent` that:
1. Queries the DB: `_db.Categories.Include(c => c.Tasks).ToListAsync()`
2. Returns a view with category name + task count + completion percentage
3. Invoke it in the Tasks Index view as a sidebar

File: `ViewComponents/CategoryStatsViewComponent.cs`
View: `Views/Shared/Components/CategoryStats/Default.cshtml`

---

## Exercise 4 — Breadcrumb System

**Task:** Build a breadcrumb system using a partial view:
1. Create a `_Breadcrumb.cshtml` partial that renders `ViewData["Breadcrumbs"]` as Bootstrap breadcrumbs
2. In each controller, set breadcrumbs:
   ```csharp
   ViewData["Breadcrumbs"] = new[] {
       ("Home", "/"), ("Tasks", "/tasks"), ("Create Task", null)
   };
   ```
3. `_Breadcrumb.cshtml` renders each item as `<li class="breadcrumb-item">`. The last item (null URL) is active.

**Expected result:**
```
Home > Tasks > Create Task
```

---

## Exercise 5 — Admin-Only ViewComponent

**Task:** Create a `RecentActivityViewComponent` that:
- If user is in "Admin" role: shows last 10 tasks created by ANY user, with user email
- If user is in "User" role: shows last 5 of THEIR own tasks

Register it in `_Layout.cshtml` so it appears in the sidebar on every page.

**Hint:** Access `HttpContext.User` inside a ViewComponent via `IHttpContextAccessor`:
```csharp
public class RecentActivityViewComponent : ViewComponent
{
    // 'User' property is available on ViewComponent base class!
    // It's the same as HttpContext.User in controllers
    var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
    bool isAdmin = UserClaimsPrincipal.IsInRole("Admin");
}
```
