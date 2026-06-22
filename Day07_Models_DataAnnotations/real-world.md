# Day 07 — Real-World Context: Models & Validation in Production

## Why Separate ViewModels from Domain Models?

This is one of the most important architectural decisions in MVC. Here's what can go wrong without it:

```csharp
// DANGEROUS — using domain model directly in form
public class UserAccount
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";  // hashed password
    public string Role { get; set; } = "User";      // could be "Admin"!
    public bool IsDeleted { get; set; }
}

// If you bind this directly in a POST action:
[HttpPost]
public IActionResult Edit(UserAccount model)  // ← DANGER
{
    // Attacker can POST: Role=Admin, IsDeleted=false, PasswordHash=anyHash
    // They can escalate their own privileges or unhide their deleted account!
    _db.Users.Update(model);
    _db.SaveChanges();
}
```

This is called **Mass Assignment** vulnerability (like the GitHub security breach of 2012). ViewModels prevent it by only exposing the fields users are allowed to change.

```csharp
// SAFE — ViewModel only has fields the user can legitimately change
public class EditProfileViewModel
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Phone]
    public string? PhoneNumber { get; set; }
}

[HttpPost]
public IActionResult Edit(EditProfileViewModel vm)
{
    // Only update specific fields — never touch Role, PasswordHash, IsDeleted
    var user = _db.Users.Find(currentUserId)!;
    user.FullName = vm.FullName;
    user.PhoneNumber = vm.PhoneNumber;
    _db.SaveChanges();
}
```

---

## Real Registration ViewModel from a SaaS App

```csharp
public class RegisterViewModel
{
    [Required, Display(Name = "Full Name")]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    [Display(Name = "Work Email")]
    [AllowedEmailDomain("company.com")]  // restrict to company emails
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
        ErrorMessage = "Password needs uppercase, lowercase, and a number")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords don't match")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = "";

    // Honeypot field — bots fill this in, humans don't
    // Not annotated with Required so it's always optional
    public string? Website { get; set; }  // if filled → spam bot, reject silently
}
```

---

## FluentValidation — The Production Alternative

In large codebases, teams often use FluentValidation instead of Data Annotations:

```csharp
// With Data Annotations (what you learned today):
[Required]
[StringLength(100, MinimumLength = 3)]
[EmailAddress]
public string Email { get; set; } = "";

// With FluentValidation:
public class RegisterValidator : AbstractValidator<RegisterViewModel>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(100)
            .EmailAddress()
            .WithMessage("Please enter a valid email");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain uppercase")
            .Matches("[0-9]").WithMessage("Password must contain a number");
    }
}
```

Data Annotations are simpler and built-in — great for learning and small projects. FluentValidation is more testable for large teams.

---

## ViewModels in API Context (Preview of Day 13)

The same ViewModel pattern applies to REST APIs, but we call them DTOs (Data Transfer Objects):

```csharp
// API DTO — what clients send to create a task
public record CreateTaskDto(
    [Required, StringLength(100)] string Title,
    [Range(1, 5)] int Priority,
    DateTime? DueDate
);

// API response DTO — what clients receive (different from domain model)
public record TaskResponseDto(
    int Id,
    string Title,
    int Priority,
    string PriorityLabel,  // computed: "High"
    bool IsCompleted,
    string DueDate,        // formatted: "Jun 21, 2025"
    string AssignedTo      // "Alice Smith" not the UserId FK
);
```

---

## Connecting to Future Days

- **Day 08:** Your annotated `TaskItem` model becomes a database entity. EF Core uses the class definition to create the database table schema.
- **Day 10:** `ModelState.IsValid` in controllers validates annotations before saving to database. Client-side validation (jQuery Validation) mirrors the same rules in the browser.
- **Day 13:** ViewModels become DTOs — the pattern is identical, just serialized to JSON instead of rendered to HTML.
- **Day 15:** The capstone `TaskItem` model will have annotations from today applied to it. The Create/Edit ViewModels are separate from the domain model.
