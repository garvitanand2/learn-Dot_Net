# Day 07 — Models & Data Annotations

**Time estimate:** 60–75 minutes  
**Daily goal:** Add validation rules to model properties with Data Annotations and understand when to use a ViewModel vs a domain model.

---

## What are Data Annotations?

Data Annotations are attributes (square-bracket decorators) applied to class properties. They serve two purposes:
1. **Validation:** Define what values are acceptable
2. **Display:** Control how properties appear in views

> **Analogy:** Data Annotations are like the rules printed on a form. "Name: required, max 50 characters." "Age: must be 18–99." The form itself (View) enforces these rules on the client side. The post office (Controller) double-checks them on the server side.

---

## Common Validation Annotations

```csharp
using System.ComponentModel.DataAnnotations;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3–100 characters")]
    [Display(Name = "Task Title")]       // label text in views
    public string Title { get; set; } = "";

    [StringLength(500)]
    [DataType(DataType.MultilineText)]   // renders as <textarea>
    public string? Description { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "Priority must be 1 (Low) to 5 (Critical)")]
    public int Priority { get; set; }

    [EmailAddress(ErrorMessage = "Must be a valid email address")]
    public string? AssigneeEmail { get; set; }

    [Phone]
    public string? ContactPhone { get; set; }

    [Url]
    public string? ReferenceUrl { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; }

    [Compare("Password", ErrorMessage = "Passwords must match")]
    public string? ConfirmPassword { get; set; }

    [RegularExpression(@"^[A-Z]{2}[0-9]{4}$", ErrorMessage = "Format: XX9999 (e.g., AB1234)")]
    public string? TaskCode { get; set; }

    [CreditCard]
    public string? CardNumber { get; set; }

    // Custom attribute — see below
    [FutureDateOnly(ErrorMessage = "Due date must be in the future")]
    public DateTime? FutureDue { get; set; }
}
```

---

## ModelState in the Controller

Validation runs automatically when model binding occurs. You check `ModelState.IsValid`:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(TaskItem model)
{
    // If any annotation fails, ModelState.IsValid is false
    if (!ModelState.IsValid)
    {
        // Re-render the form — ModelState errors are automatically shown
        // by asp-validation-for tag helpers
        return View(model);
    }

    // All validation passed — safe to save
    _db.Tasks.Add(model);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}

// Programmatic validation check
if (!ModelState.IsValid)
{
    // Get all errors as a string
    var errors = ModelState.Values
        .SelectMany(v => v.Errors)
        .Select(e => e.ErrorMessage)
        .ToList();

    // Add a model-level error (not tied to a field)
    ModelState.AddModelError("", "Please fix the errors below");
}
```

---

## Validation in the View

```razor
@model TaskItem

<form asp-action="Create" method="post">
    @Html.AntiForgeryToken()

    @* Shows model-level errors (not tied to a field) *@
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        @* Label uses [Display(Name="Task Title")] if set *@
        <label asp-for="Title" class="form-label"></label>
        <input asp-for="Title" class="form-control" />
        @* Shows validation error for this field *@
        <span asp-validation-for="Title" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="DueDate" class="form-label"></label>
        @* DataType.Date → renders as <input type="date"> *@
        <input asp-for="DueDate" class="form-control" />
        <span asp-validation-for="DueDate" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Save</button>
</form>

@* Add client-side validation (shows errors without server round-trip) *@
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

---

## Custom Validation Attribute

When built-in attributes aren't enough:

```csharp
// Custom validation attribute
public class FutureDateOnlyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is DateTime date && date.Date <= DateTime.Today)
        {
            return new ValidationResult(ErrorMessage ?? "Date must be in the future");
        }
        return ValidationResult.Success;
    }
}

// Custom attribute using IValidatableObject (on the class)
public class CreateTaskViewModel : IValidatableObject
{
    [Required]
    public string Title { get; set; } = "";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Class-level validation — cross-field rules
    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "End date must be after start date",
                new[] { nameof(EndDate) }
            );
        }
    }
}
```

---

## ViewModels — The Critical Pattern

A **domain model** represents database structure. A **ViewModel** represents what a specific view needs. These are often different.

### Domain Model (maps to database table)
```csharp
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public string UserId { get; set; } = "";       // FK to users table
    public int CategoryId { get; set; }             // FK to categories table
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    // ... navigation properties
}
```

### ViewModel for Create Form (only what the user fills in)
```csharp
public class CreateTaskViewModel
{
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = "";

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required, Range(1, 5)]
    [Display(Name = "Priority")]
    public int Priority { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime? DueDate { get; set; }

    // UserId is set from the logged-in user — not exposed to UI
    // CreatedAt is set server-side — not exposed to UI
    // CategoryId becomes a select list
    public int? CategoryId { get; set; }

    // Dropdown data (not part of model binding)
    public List<SelectListItem> Categories { get; set; } = new();
}
```

### ViewModel for Index/List (what the list view shows)
```csharp
public class TaskIndexViewModel
{
    public IEnumerable<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public int PendingCount { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public string? SearchQuery { get; set; }
    public string? FilterStatus { get; set; }
}
```

### Controller using the ViewModel
```csharp
[HttpGet("create")]
public IActionResult Create()
{
    var vm = new CreateTaskViewModel
    {
        Categories = _db.Categories
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList()
    };
    return View(vm);
}

[HttpPost("")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(CreateTaskViewModel vm)
{
    if (!ModelState.IsValid)
    {
        // Re-populate the categories dropdown (lost on POST)
        vm.Categories = _db.Categories
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();
        return View(vm);
    }

    // Map ViewModel → Domain Model (never trust user to set UserId or CreatedAt)
    var task = new TaskItem
    {
        Title       = vm.Title,
        Description = vm.Description,
        Priority    = vm.Priority,
        DueDate     = vm.DueDate,
        CategoryId  = vm.CategoryId ?? 1,
        UserId      = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        CreatedAt   = DateTime.UtcNow,
    };

    _db.Tasks.Add(task);
    await _db.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}
```

---

## Key Takeaways

- Data Annotations are attributes that add metadata to model properties
- Validation runs server-side always; client-side is a UX convenience
- Always check `ModelState.IsValid` before saving — never trust raw input
- Use `IValidatableObject` for cross-field validation rules
- ViewModels are NOT the same as domain models — use separate classes for forms and lists
- Map ViewModel → Domain Model in the controller, not the other way around
- Never expose fields like `UserId`, `CreatedAt`, or soft-delete flags to the UI

---

**Tomorrow Preview:** Day 08 introduces Entity Framework Core — how to persist your models to a real database with migrations.
