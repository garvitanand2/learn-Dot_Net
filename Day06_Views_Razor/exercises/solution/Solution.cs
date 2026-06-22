// Day 06 — Views & Razor Solutions
// These are the C# controller parts. The .cshtml view code is shown as strings below.
// Create a real MVC project to use these.

Console.WriteLine("── Day 06 Solutions: View Code Reference ──\n");

// ── SOLUTION 1 — Products Index View ─────────────────────────────────────────
Console.WriteLine("=== Products/Index.cshtml ===");
Console.WriteLine(@"
@model IEnumerable<Product>
@{
    ViewData[""Title""] = ""Products"";
}

<div class=""d-flex justify-content-between align-items-center mb-3"">
    <h1>Products <small class=""text-muted fs-5"">(@Model.Count() items)</small></h1>
    <a asp-action=""Create"" class=""btn btn-primary"">+ Add Product</a>
</div>

<table class=""table table-hover"">
    <thead class=""table-dark"">
        <tr>
            <th>Name</th><th>Category</th><th>Price</th><th>Stock</th>
        </tr>
    </thead>
    <tbody>
    @foreach (var item in Model)
    {
        <tr>
            <td>@item.Name</td>
            <td><span class=""badge bg-secondary"">@item.Category</span></td>
            <td>@item.Price.ToString(""C"")</td>
            <td class=""@(item.Stock == 0 ? ""text-danger fw-bold"" : """")"">
                @(item.Stock == 0 ? ""Out of Stock"" : item.Stock.ToString())
            </td>
        </tr>
    }
    </tbody>
</table>
");

// ── SOLUTION 2 — Layout ───────────────────────────────────────────────────────
Console.WriteLine("=== Views/Shared/_Layout.cshtml (key parts) ===");
Console.WriteLine(@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"" />
    <title>@ViewData[""Title""] — My Learning App</title>
    <link rel=""stylesheet"" href=""~/lib/bootstrap/css/bootstrap.min.css"" />
    @RenderSection(""Styles"", required: false)
</head>
<body>
<nav class=""navbar navbar-expand-lg navbar-dark bg-dark"">
    <div class=""container"">
        <a class=""navbar-brand"" asp-controller=""Home"" asp-action=""Index"">MyApp</a>
        <div class=""navbar-nav"">
            <a class=""nav-link text-white"" asp-controller=""Home""     asp-action=""Index"">Home</a>
            <a class=""nav-link text-white"" asp-controller=""Products"" asp-action=""Index"">Products</a>
            <a class=""nav-link text-white"" asp-controller=""Tasks""    asp-action=""Index"">Tasks</a>
            <a class=""nav-link text-white"" asp-controller=""Home""     asp-action=""About"">About</a>
        </div>
        <span class=""navbar-text text-white"">@(User.Identity?.Name ?? ""Guest"")</span>
    </div>
</nav>

<div class=""container mt-4"">
    @if (TempData[""Success""] is string msg) {
        <div class=""alert alert-success alert-dismissible fade show"">
            @msg
            <button type=""button"" class=""btn-close"" data-bs-dismiss=""alert""></button>
        </div>
    }
    @RenderBody()
</div>

<footer class=""bg-light text-center py-3 mt-5 border-top"">
    &copy; 2025 My Learning App
</footer>

<script src=""~/lib/bootstrap/js/bootstrap.bundle.min.js""></script>
@RenderSection(""Scripts"", required: false)
</body>
</html>
");

// ── SOLUTION 3 — Create Form ──────────────────────────────────────────────────
Console.WriteLine("=== Views/Products/Create.cshtml ===");
Console.WriteLine(@"
@model Product
@{
    ViewData[""Title""] = ""Add Product"";
}

<h1>Add Product</h1>
<hr />

<div class=""row"">
<div class=""col-md-6"">
<form asp-action=""Create"" method=""post"">
    @Html.AntiForgeryToken()

    <div class=""mb-3"">
        <label asp-for=""Name"" class=""form-label""></label>
        <input asp-for=""Name"" class=""form-control"" />
        <span asp-validation-for=""Name"" class=""text-danger""></span>
    </div>

    <div class=""mb-3"">
        <label asp-for=""Category"" class=""form-label""></label>
        <select asp-for=""Category"" class=""form-select""
                asp-items=""@(new SelectList(new[]{ ""Electronics"", ""Books"", ""Clothing"" }))"">
            <option value="""">-- Select --</option>
        </select>
        <span asp-validation-for=""Category"" class=""text-danger""></span>
    </div>

    <div class=""mb-3"">
        <label asp-for=""Price"" class=""form-label""></label>
        <input asp-for=""Price"" class=""form-control"" type=""number"" step=""0.01"" min=""0"" />
        <span asp-validation-for=""Price"" class=""text-danger""></span>
    </div>

    <div class=""mb-3"">
        <label asp-for=""Stock"" class=""form-label""></label>
        <input asp-for=""Stock"" class=""form-control"" type=""number"" min=""0"" />
    </div>

    <button type=""submit"" class=""btn btn-primary"">Save</button>
    <a asp-action=""Index"" class=""btn btn-secondary ms-2"">Cancel</a>
</form>
</div>
</div>

@section Scripts {
    <partial name=""_ValidationScriptsPartial"" />
}
");

// ── SOLUTION 4 — Partial View ─────────────────────────────────────────────────
Console.WriteLine("=== Views/Shared/_ProductCard.cshtml ===");
Console.WriteLine(@"
@model Product

<div class=""card h-100 shadow-sm"">
    <div class=""card-body"">
        <h5 class=""card-title"">@Model.Name</h5>
        <span class=""badge bg-secondary mb-2"">@Model.Category</span>
        <p class=""card-text fs-4 text-primary"">@Model.Price.ToString(""C"")</p>
        @if (Model.Stock == 0) {
            <span class=""badge bg-danger"">Out of Stock</span>
        } else if (Model.Stock < 10) {
            <span class=""badge bg-warning text-dark"">Low Stock: @Model.Stock</span>
        } else {
            <span class=""badge bg-success"">In Stock (@Model.Stock)</span>
        }
    </div>
    <div class=""card-footer"">
        <a asp-action=""Details"" asp-route-id=""@Model.Id"" class=""btn btn-sm btn-outline-primary"">
            View Details
        </a>
    </div>
</div>
");

// ── SOLUTION 5 — Dashboard View ───────────────────────────────────────────────
Console.WriteLine("=== Views/Home/Dashboard.cshtml ===");
Console.WriteLine(@"
@{
    ViewData[""Title""] = ""Dashboard"";
    int taskCount     = (int)(ViewBag.TaskCount ?? 0);
    int completed     = (int)(ViewBag.CompletedCount ?? 0);
    int pending       = (int)(ViewBag.PendingCount ?? 0);
}

@section Styles {
    <style>
        .stats-bar { background: #e3f2fd; border-radius: 8px; padding: 20px; }
        .stat-card { text-align: center; }
        .stat-number { font-size: 2.5rem; font-weight: bold; }
    </style>
}

<h1>Dashboard</h1>

<div class=""stats-bar mb-4"">
    <div class=""row"">
        <div class=""col stat-card"">
            <div class=""stat-number text-primary"">@taskCount</div>
            <div>Total Tasks</div>
        </div>
        <div class=""col stat-card"">
            <div class=""stat-number text-success"">@completed</div>
            <div>Completed</div>
        </div>
        <div class=""col stat-card"">
            <div class=""stat-number text-warning"">@pending</div>
            <div>Pending</div>
        </div>
    </div>
</div>

<h4>Recent Activity</h4>
<ul class=""list-group"">
@if (ViewBag.RecentActivity is IEnumerable<string> activities) {
    foreach (var activity in activities) {
        <li class=""list-group-item"">@activity</li>
    }
}
</ul>

@section Scripts {
    <script>
        console.log('Dashboard loaded — @taskCount tasks');
    </script>
}
");

Console.WriteLine("\n✓ Copy these view templates into your MVC project's Views/ folder!");
