// Day 07 — Data Annotations & ViewModels Solutions
using System.ComponentModel.DataAnnotations;

static IList<string> Validate(object model)
{
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(model, new ValidationContext(model), results, true);
    return results.Select(r => r.ErrorMessage ?? "Error").ToList();
}

static void PrintValidation(string label, object model)
{
    var errors = Validate(model);
    if (errors.Count == 0)
        Console.WriteLine($"{label}: 0 errors ✓");
    else
        foreach (var e in errors)
            Console.WriteLine($"{label}: {errors.Count} error(s) — {e}");
}

// ── SOLUTION 1 — User Registration Model ─────────────────────────────────────
Console.WriteLine("── Exercise 1: User Registration ──");

PrintValidation("Obj 1 (valid)", new RegisterViewModel {
    FullName = "Alice Johnson", Email = "alice@example.com",
    Password = "SecureP@ss123", ConfirmPassword = "SecureP@ss123",
    DateOfBirth = DateTime.Today.AddYears(-25), PhoneNumber = "555-1234",
    AgreeToTerms = true
});

PrintValidation("Obj 2 (password mismatch)", new RegisterViewModel {
    FullName = "Bob", Email = "bob@example.com",
    Password = "pass1234", ConfirmPassword = "different",
    DateOfBirth = DateTime.Today.AddYears(-20), AgreeToTerms = true
});

PrintValidation("Obj 3 (underage)", new RegisterViewModel {
    FullName = "Young User", Email = "young@example.com",
    Password = "pass1234", ConfirmPassword = "pass1234",
    DateOfBirth = DateTime.Today.AddYears(-16), AgreeToTerms = true
});

PrintValidation("Obj 4 (bad email)", new RegisterViewModel {
    FullName = "Test User", Email = "not-an-email",
    Password = "pass1234", ConfirmPassword = "pass1234",
    DateOfBirth = DateTime.Today.AddYears(-25), AgreeToTerms = true
});

class RegisterViewModel
{
    [Required, StringLength(60, MinimumLength = 2)] public string FullName { get; set; } = "";
    [Required, EmailAddress(ErrorMessage = "Please enter a valid email address")] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Compare("Password", ErrorMessage = "Passwords do not match"), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
    [Required, AtLeast18(ErrorMessage = "You must be at least 18 years old")] public DateTime DateOfBirth { get; set; }
    [Phone] public string? PhoneNumber { get; set; }
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to terms")] public bool AgreeToTerms { get; set; }
}

class AtLeast18Attribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? v, ValidationContext ctx)
        => v is DateTime d && (DateTime.Today - d).TotalDays / 365.25 < 18
            ? new ValidationResult(ErrorMessage)
            : ValidationResult.Success;
}

// ── SOLUTION 2 — IValidatableObject ──────────────────────────────────────────
Console.WriteLine("\n── Exercise 2: Event with Cross-Field Validation ──");

PrintValidation("Valid event", new EventViewModel {
    EventName = "Tech Conference", StartDate = DateTime.Today.AddDays(10),
    EndDate = DateTime.Today.AddDays(12), MaxAttendees = 500, TicketPrice = 99m
});

PrintValidation("End before start", new EventViewModel {
    EventName = "Bad Event", StartDate = DateTime.Today.AddDays(10),
    EndDate = DateTime.Today.AddDays(5), MaxAttendees = 100, TicketPrice = 0m
});

PrintValidation("Paid event too small", new EventViewModel {
    EventName = "Small Paid Event", StartDate = DateTime.Today.AddDays(1),
    EndDate = DateTime.Today.AddDays(2), MaxAttendees = 5, TicketPrice = 50m
});

class EventViewModel : IValidatableObject
{
    [Required, StringLength(100, MinimumLength = 3)] public string EventName { get; set; } = "";
    [Required] public DateTime StartDate { get; set; }
    [Required] public DateTime EndDate { get; set; }
    [Required, Range(1, 10000)] public int MaxAttendees { get; set; }
    [Range(0, 9999.99)] public decimal TicketPrice { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (EndDate <= StartDate) yield return new ValidationResult("End date must be after start date", new[] { nameof(EndDate) });
        if (TicketPrice > 0 && MaxAttendees < 10) yield return new ValidationResult("Paid events need at least 10 attendees", new[] { nameof(MaxAttendees) });
        if ((EndDate - StartDate).TotalDays > 365) yield return new ValidationResult("Events can't be longer than 1 year", new[] { nameof(EndDate) });
    }
}

// ── SOLUTION 3 — ViewModel Mapping ────────────────────────────────────────────
Console.WriteLine("\n── Exercise 3: ViewModel vs Domain Model ──");

var createVm = new CreateProductViewModel { Name = "Laptop Pro", Price = 1299.99m, Category = "Electronics", Stock = 15 };
var product = MapToProduct(createVm, userId: "user-123");
Console.WriteLine($"Domain model: {product.Name} | CreatedBy: {product.CreatedByUserId} | CreatedAt: {product.CreatedAt:g}");

var summary = ToSummary(product);
Console.WriteLine($"Summary ViewModel: {summary.NameAndCategory} | {summary.PriceDisplay}");

Product MapToProduct(CreateProductViewModel vm, string userId) => new Product
{ Name = vm.Name, Price = vm.Price, Category = vm.Category, Stock = vm.Stock,
  CreatedByUserId = userId, CreatedAt = DateTime.UtcNow };

ProductListItemViewModel ToSummary(Product p) => new ProductListItemViewModel
{ Id = p.Id, NameAndCategory = $"{p.Name} ({p.Category})", PriceDisplay = p.Price.ToString("C") };

class Product { public int Id; public string Name = ""; public decimal Price; public string Category = ""; public int Stock; public string CreatedByUserId = ""; public DateTime CreatedAt; public bool IsDeleted; }
class CreateProductViewModel { [Required, StringLength(100)] public string Name { get; set; } = ""; [Range(0, 100000)] public decimal Price { get; set; }; [Required] public string Category { get; set; } = ""; [Range(0, 10000)] public int Stock { get; set; } }
class EditProductViewModel { [Required, StringLength(100)] public string Name { get; set; } = ""; [Range(0, 100000)] public decimal Price { get; set; }; [Range(0, 10000)] public int Stock { get; set; } }
class ProductListItemViewModel { public int Id; public string NameAndCategory = ""; public string PriceDisplay = ""; }

// ── SOLUTION 4 — Custom Domain Validator ──────────────────────────────────────
Console.WriteLine("\n── Exercise 4: Allowed Email Domain Validator ──");

void TestEmail(string email) {
    var vm = new TeamMemberViewModel { WorkEmail = email, Name = "Test" };
    var errors = Validate(vm);
    Console.WriteLine($"{email,-30} → {(errors.Count == 0 ? "VALID ✓" : "INVALID: " + errors[0])}");
}
TestEmail("alice@company.com");
TestEmail("bob@partner.org");
TestEmail("carol@gmail.com");

class TeamMemberViewModel {
    [Required, StringLength(50)] public string Name { get; set; } = "";
    [Required, AllowedEmailDomain("company.com", "partner.org", ErrorMessage = "Email must be from: {0}")] public string WorkEmail { get; set; } = "";
}

class AllowedEmailDomainAttribute : ValidationAttribute {
    private readonly string[] _domains;
    public AllowedEmailDomainAttribute(params string[] domains) { _domains = domains; }
    protected override ValidationResult? IsValid(object? v, ValidationContext ctx) {
        if (v is string email && email.Contains('@')) {
            var domain = email.Split('@')[1];
            if (_domains.Contains(domain)) return ValidationResult.Success;
            return new ValidationResult(string.Format(ErrorMessage ?? "Email must be from: {0}", string.Join(", ", _domains)));
        }
        return new ValidationResult("Invalid email format");
    }
}

// ── SOLUTION 5 — Blog Post Model Chain ────────────────────────────────────────
Console.WriteLine("\n── Exercise 5: Blog Post Model Chain ──");

var domainPost = new BlogPost {
    Id = 1, Title = "Getting Started with C#",
    Content = "C# is a modern, type-safe, object-oriented language developed by Microsoft. It powers millions of applications worldwide...",
    AuthorId = "auth-001", AuthorName = "Alice",
    PublishedAt = new DateTime(2025, 6, 1), IsPublished = true, CommentCount = 2
};

var summary = ToBlogSummary(domainPost);
Console.WriteLine($"Summary: '{summary.Title}' by {summary.AuthorName} ({summary.PublishedDate}) — '{summary.Excerpt}'");

var detail = toBlogDetail(domainPost);
Console.WriteLine($"Detail: '{detail.Title}', {detail.CommentCount} comments, Published: {detail.IsPublished}");

static BlogPostSummaryViewModel ToBlogSummary(BlogPost p) => new() {
    Title = p.Title, AuthorName = p.AuthorName,
    PublishedDate = p.PublishedAt?.ToString("MMM dd") ?? "Draft",
    Excerpt = p.Content.Length > 30 ? p.Content[..30] + "..." : p.Content
};

static BlogPostDetailViewModel toBlogDetail(BlogPost p) => new() {
    Title = p.Title, Content = p.Content, AuthorName = p.AuthorName,
    IsPublished = p.IsPublished, CommentCount = p.CommentCount,
    PublishedAt = p.PublishedAt
};

class BlogPost { public int Id; public string Title = ""; public string Content = ""; public string AuthorId = ""; public string AuthorName = ""; public DateTime? PublishedAt; public bool IsPublished; public int CommentCount; }
class CreateBlogPostViewModel { [Required, StringLength(200, MinimumLength = 5)] public string Title { get; set; } = ""; [Required] public string Content { get; set; } = ""; public string Tags { get; set; } = ""; }
class EditBlogPostViewModel { [Required, StringLength(200)] public string Title { get; set; } = ""; [Required] public string Content { get; set; } = ""; }
class BlogPostSummaryViewModel { public string Title = ""; public string AuthorName = ""; public string PublishedDate = ""; public string Excerpt = ""; }
class BlogPostDetailViewModel { public string Title = ""; public string Content = ""; public string AuthorName = ""; public bool IsPublished; public int CommentCount; public DateTime? PublishedAt; }

Console.WriteLine("\n✓ All Day 07 exercises complete!");
