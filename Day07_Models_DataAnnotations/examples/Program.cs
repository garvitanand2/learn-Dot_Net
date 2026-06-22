// Day 07 — Models & Data Annotations: Console Demonstration
// Run: dotnet new console -n Day07 && cd Day07
// Add NuGet: dotnet add package System.ComponentModel.Annotations
// (copy this file as Program.cs) && dotnet run

using System.ComponentModel.DataAnnotations;

// ── EXAMPLE 1 — Annotated Model Validation ───────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Data Annotations Validation ===\n");

static IList<string> Validate(object model)
{
    var results = new List<ValidationResult>();
    var ctx = new ValidationContext(model);
    Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);
    return results.Select(r => r.ErrorMessage ?? "Unknown error").ToList();
}

// Valid task
var validTask = new TaskItem
{
    Title       = "Build API endpoint",
    Priority    = 3,
    DueDate     = DateTime.Today.AddDays(5),
    AssigneeEmail = "dev@company.com"
};

var validationErrors = Validate(validTask);
Console.WriteLine($"Valid task errors: {validationErrors.Count} (expected 0)");

// Invalid task — multiple violations
var invalidTask = new TaskItem
{
    Title       = "AB",              // too short (min 3)
    Priority    = 10,               // out of range (1-5)
    DueDate     = DateTime.MinValue, // not set properly
    AssigneeEmail = "not-an-email"  // invalid email
};

var errors = Validate(invalidTask);
Console.WriteLine($"\nInvalid task errors: {errors.Count}");
foreach (var err in errors)
    Console.WriteLine($"  • {err}");

// ── EXAMPLE 2 — Custom Validation Attribute ───────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Custom Validation Attribute ===");

var pastDueTask = new TaskItem
{
    Title    = "Old Task",
    Priority = 2,
    DueDate  = DateTime.Today.AddDays(-1)  // yesterday — should fail custom validator
};

var pastErrors = Validate(pastDueTask);
Console.WriteLine($"Past-due task errors:");
foreach (var e in pastErrors) Console.WriteLine($"  • {e}");

// ── EXAMPLE 3 — IValidatableObject Cross-Field Validation ────────────────────
Console.WriteLine("\n=== EXAMPLE 3: IValidatableObject ===");

var validProject = new ProjectViewModel
{
    Name      = "Website Redesign",
    StartDate = DateTime.Today,
    EndDate   = DateTime.Today.AddDays(30),
    Budget    = 5000m
};
var validProjectErrors = Validate(validProject);
Console.WriteLine($"Valid project errors: {validProjectErrors.Count}");

var invalidProject = new ProjectViewModel
{
    Name      = "Bad Project",
    StartDate = DateTime.Today.AddDays(10),
    EndDate   = DateTime.Today.AddDays(5),  // end before start!
    Budget    = -100m                        // negative budget
};
var projectErrors = Validate(invalidProject);
Console.WriteLine($"\nInvalid project errors: {projectErrors.Count}");
foreach (var e in projectErrors) Console.WriteLine($"  • {e}");

// ── EXAMPLE 4 — ViewModel Pattern ────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Domain Model vs ViewModel ===");

// Simulate: user submits create form
var formData = new CreateTaskViewModel
{
    Title       = "Implement login feature",
    Description = "Use ASP.NET Core Identity",
    Priority    = 4,
    DueDate     = DateTime.Today.AddDays(7),
    CategoryId  = 2
};

// Validate the ViewModel
var formErrors = Validate(formData);
if (formErrors.Count == 0)
{
    // Map ViewModel → Domain Model (controller would do this)
    var domainTask = new TaskItem
    {
        Title       = formData.Title,
        Description = formData.Description,
        Priority    = formData.Priority,
        DueDate     = formData.DueDate!.Value,
        // UserId = current user (from auth)
        // CreatedAt = DateTime.UtcNow
        // CategoryId = formData.CategoryId
    };

    Console.WriteLine("Form valid! Domain model created:");
    Console.WriteLine($"  Title:    {domainTask.Title}");
    Console.WriteLine($"  Priority: {domainTask.Priority}");
    Console.WriteLine($"  Due:      {domainTask.DueDate:MMM dd, yyyy}");
    Console.WriteLine("  (UserId and CreatedAt set server-side — never from user input)");
}

// ── EXAMPLE 5 — Enum and Select List ─────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Enum-based Priority ===");

var priorities = Enum.GetValues<TaskPriority>();
Console.WriteLine("Priority options for dropdown:");
foreach (var p in priorities)
{
    var displayAttr = typeof(TaskPriority)
        .GetField(p.ToString())
        ?.GetCustomAttributes(typeof(DisplayAttribute), false)
        .Cast<DisplayAttribute>()
        .FirstOrDefault();

    Console.WriteLine($"  Value={((int)p)}, Name={p}, Display='{displayAttr?.Name ?? p.ToString()}'");
}

Console.WriteLine("\n✓ Day 07 complete!");

// ── Models ────────────────────────────────────────────────────────────────────

public enum TaskPriority
{
    [Display(Name = "1 - Low")]      Low      = 1,
    [Display(Name = "2 - Medium")]   Medium   = 2,
    [Display(Name = "3 - High")]     High     = 3,
    [Display(Name = "4 - Critical")] Critical = 4,
    [Display(Name = "5 - Blocker")]  Blocker  = 5
}

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3–100 characters")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = "";

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    [Range(1, 5, ErrorMessage = "Priority must be between 1 (Low) and 5 (Critical)")]
    public int Priority { get; set; }

    [EmailAddress(ErrorMessage = "Must be a valid email address")]
    public string? AssigneeEmail { get; set; }

    [Required]
    [FutureDateOnly(ErrorMessage = "Due date must be today or in the future")]
    public DateTime DueDate { get; set; }
}

// Custom validation attribute
public class FutureDateOnlyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is DateTime date && date.Date < DateTime.Today)
            return new ValidationResult(ErrorMessage ?? "Date must be today or in the future");
        return ValidationResult.Success;
    }
}

// IValidatableObject example
public class ProjectViewModel : IValidatableObject
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = "";

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Range(0, 10_000_000, ErrorMessage = "Budget must be positive")]
    public decimal Budget { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (EndDate < StartDate)
            yield return new ValidationResult("End date must be after start date", new[] { nameof(EndDate) });

        if ((EndDate - StartDate).TotalDays < 1)
            yield return new ValidationResult("Project must be at least 1 day", new[] { nameof(EndDate) });
    }
}

// ViewModel for create form
public class CreateTaskViewModel
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = "";

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required, Range(1, 5)]
    [Display(Name = "Priority (1=Low, 5=Critical)")]
    public int Priority { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }
}
