# Day 10 — Forms & Model Binding

**Time estimate:** 60–75 minutes  
**Daily goal:** Understand how HTML form fields automatically map to C# objects (model binding), use anti-forgery protection, and display flash messages.

---

## How Model Binding Works

When a form is submitted, the browser sends key-value pairs:
```
POST /tasks
Content-Type: application/x-www-form-urlencoded

Title=Buy+groceries&Priority=2&DueDate=2025-06-30&CategoryId=3
```

ASP.NET MVC's model binder reads these and fills in a C# object:

```csharp
// Before binding: model is null / empty
[HttpPost("")]
public async Task<IActionResult> Create(TaskItem model)
// After binding: model.Title = "Buy groceries", model.Priority = 2, etc.
```

> **Analogy:** Model binding is like autofill on a paper form. The browser is the person filling it in. The model binder is the office assistant who takes the completed paper, reads each field, and types the values into the computer system.

---

## Form → Model: The Mechanics

The key rule: **the `name` attribute of an `<input>` must match the C# property name** (case-insensitive).

```html
<!-- HTML form fields -->
<input name="Title" value="Buy groceries" />
<input name="Priority" value="2" />
<input name="IsCompleted" value="true" />
<input name="DueDate" type="date" value="2025-06-30" />
```

```csharp
// Model binder maps by name:
public class TaskItem
{
    public string Title { get; set; }       // ← matches name="Title"
    public int Priority { get; set; }       // ← converted string "2" → int 2
    public bool IsCompleted { get; set; }   // ← "true" → true
    public DateTime? DueDate { get; set; }  // ← "2025-06-30" → DateTime
}
```

---

## Tag Helper Forms

```razor
@model CreateTaskViewModel

<form asp-action="Create" asp-controller="Tasks" method="post">
    @Html.AntiForgeryToken()

    <div class="mb-3">
        <label asp-for="Title" class="form-label"></label>
        @* Renders: <input type="text" id="Title" name="Title" value="@Model.Title" /> *@
        <input asp-for="Title" class="form-control" />
        <span asp-validation-for="Title" class="text-danger small"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Priority" class="form-label"></label>
        @* Renders: <select id="Priority" name="Priority"> with options *@
        <select asp-for="Priority" class="form-select"
                asp-items="@(new SelectList(new[] {
                    new { Value = 1, Text = "Low" },
                    new { Value = 2, Text = "Medium" },
                    new { Value = 3, Text = "High" }
                }, "Value", "Text"))">
        </select>
        <span asp-validation-for="Priority" class="text-danger small"></span>
    </div>

    <div class="mb-3">
        <label asp-for="DueDate" class="form-label"></label>
        @* DataType.Date → type="date" → browser shows date picker *@
        <input asp-for="DueDate" class="form-control" />
    </div>

    <div class="form-check mb-3">
        @* Checkbox binding — note the hidden input (explains below) *@
        <input asp-for="IsCompleted" class="form-check-input" type="checkbox" />
        <label asp-for="IsCompleted" class="form-check-label"></label>
    </div>

    <button type="submit" class="btn btn-primary">Create Task</button>
    <a asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

---

## Anti-Forgery Tokens (CSRF Protection)

```razor
@* In the form — adds a hidden field *@
@Html.AntiForgeryToken()
@* Renders: <input type="hidden" name="__RequestVerificationToken" value="CfDJ8...randomtoken..." /> *@
```

```csharp
@* In the controller — validates the token *@
[HttpPost]
[ValidateAntiForgeryToken]  // ← throws 400 if token missing or invalid
public async Task<IActionResult> Create(TaskItem model) { ... }
```

Without this, an attacker's website could submit forms to your app using the logged-in user's session. The token is unique per user per session — the attacker can't forge it.

**Modern alternative:** Use `<form>` tag helper which automatically adds the token:
```razor
<form asp-action="Create" method="post">
@* Token is added automatically when asp-action is used *@
```

---

## Checkbox Binding — Special Case

Checkboxes are tricky because unchecked boxes send nothing (not `false`):

```razor
@* MVC generates a pair: checkbox + hidden input *@
<input asp-for="IsCompleted" type="checkbox" />
@* Actually renders as:
   <input type="checkbox" id="IsCompleted" name="IsCompleted" value="true" />
   <input type="hidden"   name="IsCompleted" value="false" />
   
   If checkbox checked:  browser sends IsCompleted=true&IsCompleted=false → binder takes "true"
   If checkbox unchecked: browser only sends IsCompleted=false → binder gets false ✓
*@
```

---

## [Bind] and Overposting Protection

```csharp
// Without [Bind] — user could POST any field, including hidden ones
[HttpPost]
public async Task<IActionResult> Create(TaskItem model)
// User could send: UserId=admin-user-id, IsDeleted=false, Role=Admin

// With [Bind] — only listed properties are bound
[HttpPost]
public async Task<IActionResult> Create([Bind("Title,Description,Priority,DueDate,CategoryId")] TaskItem model)
// UserId, IsDeleted, Role are IGNORED even if sent

// Better — use a ViewModel that only has the user-editable fields (Day 07 pattern)
[HttpPost]
public async Task<IActionResult> Create(CreateTaskViewModel vm)
// ViewModel doesn't have UserId/IsDeleted fields → can't be bound at all
```

---

## TempData vs ViewBag vs ViewData

| | Survives redirect? | Lives until | Type |
|--|---|---|---|
| `ViewBag.X` | No | End of action | dynamic |
| `ViewData["X"]` | No | End of action | object |
| `TempData["X"]` | Yes (1 redirect) | Consumed or next request | object |
| `Session["X"]` | Yes (all requests) | Session expires | byte[] |

```csharp
// Controller — set TempData after a successful POST
TempData["Success"] = "Task created successfully!";
TempData["Warning"] = "Due date is in the past";
return RedirectToAction(nameof(Index));  // redirect happens here

// Controller — in the redirected-to action
// TempData is still available, then consumed automatically
```

```razor
@* View — show flash messages *@
@if (TempData["Success"] is string successMsg) {
    <div class="alert alert-success alert-dismissible">
        <span>@successMsg</span>
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}
@if (TempData["Warning"] is string warnMsg) {
    <div class="alert alert-warning">@warnMsg</div>
}
```

---

## Binding from Different Sources

```csharp
// Binding sources (explicit)
public IActionResult Search(
    [FromQuery]  string? q,              // from ?q=laptop
    [FromRoute]  int id,                 // from /tasks/5
    [FromForm]   TaskItem model,         // from POST form body
    [FromHeader] string? apiVersion,     // from request header
    [FromBody]   SearchFilterDto? filter // from JSON request body
) { ... }

// When not specified, MVC tries: Route → Query string → Form → Request body (in order)
```

---

## Key Takeaways

- Model binding maps form field `name` attributes to C# class property names
- Tag Helpers (`asp-for`) generate the correct `id`, `name`, and `value` attributes automatically
- Always use `[ValidateAntiForgeryToken]` on POST actions to prevent CSRF attacks
- Checkboxes need the hidden input trick — MVC Tag Helpers handle this automatically
- Use `[Bind("Prop1,Prop2")]` or ViewModels to prevent overposting
- `TempData` is the right tool for flash messages after a redirect
- `ModelState.IsValid` must be true before saving to the database

---

**Tomorrow Preview:** Day 11 introduces ASP.NET Core Identity — user registration, login, logout, and protecting pages with `[Authorize]`.
