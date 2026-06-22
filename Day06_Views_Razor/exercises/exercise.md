# Day 06 Exercises — Views & Razor Syntax

**Setup:** Use a real MVC project: `dotnet new mvc -n Day06Exercise`

---

## Exercise 1 — Basic Razor View

**Task:** Create a `Products` controller with an `Index()` action that passes a `List<Product>` to the view. Create the `Views/Products/Index.cshtml` view that:
- Shows a heading with the product count
- Renders a table with columns: Name, Category, Price, Stock
- Prices formatted as currency (e.g., $29.99)
- Rows with Stock = 0 show "Out of Stock" in red
- An "Add Product" button that links to `/Products/Create`

**Expected result:** A styled product table at `/Products`

**Hint:** Use `@model IEnumerable<Product>`. Use `@foreach`. For the red class, use `@(item.Stock == 0 ? "text-danger" : "")`.

---

## Exercise 2 — Shared Layout

**Task:** Modify `_Layout.cshtml` to:
- Add a navigation bar with links to: Home, Products, Tasks, About
- Add a footer with "© 2025 My Learning App"
- Show the current user's name in the nav if logged in (use `@User.Identity?.Name ?? "Guest"`)
- Add a flash message section that shows `TempData["Success"]` as a green alert if present

Test by setting `TempData["Success"] = "Welcome!"` in `HomeController.Index()`.

**Hint:** The nav links use `asp-controller` and `asp-action` attributes. For the alert, use `@if (TempData["Success"] is string msg)`.

---

## Exercise 3 — Create Form

**Task:** Create a `Create` GET action in `ProductsController` that shows a form. Create `Views/Products/Create.cshtml` with:
- Fields: Name (text), Category (select: Electronics/Books/Clothing), Price (number), Stock (number)
- A "Cancel" link back to the list
- Client-side validation script (include `@section Scripts { ... }` with jQuery Validation)

**Hint:** Use `asp-for="Name"`, `asp-validation-for="Name"`. For the select, use `asp-items`.

---

## Exercise 4 — Partial View

**Task:** Create a partial view `Views/Shared/_ProductCard.cshtml` that accepts a `Product` model and displays it as a Bootstrap card (title, price badge, stock indicator). Use this partial in the Products Index view instead of the table rows.

```razor
@* Usage in Index.cshtml *@
<div class="row">
@foreach (var product in Model) {
    <div class="col-md-4">
        <partial name="_ProductCard" model="product" />
    </div>
}
</div>
```

**Hint:** The partial view starts with `@model Product`. No `@{Layout = null;}` needed for partials.

---

## Exercise 5 — ViewData and Sections

**Task:** Create a `Dashboard` action in `HomeController` that:
1. Sets `ViewData["Title"] = "Dashboard"`
2. Passes 3 stats via ViewBag: `TaskCount`, `CompletedCount`, `PendingCount`
3. Sets a list of "recent activity" items via `ViewBag.RecentActivity`

Create `Views/Home/Dashboard.cshtml` that:
- Shows a 3-column stats bar using Bootstrap cards
- Lists recent activity items
- Injects a `@section Scripts` that runs `console.log("Dashboard loaded")` in the browser console
- Injects a `@section Styles` with custom CSS that makes the stats bar background light-blue

**Hint:** `@section Styles { <style>.stats { background: #e3f2fd; }</style> }` — remember to add `@RenderSection("Styles", required: false)` to your `_Layout.cshtml` head.
