# Day 07 Exercises — Models & Data Annotations

---

## Exercise 1 — Annotate a User Registration Model

**Task:** Create a `RegisterViewModel` with these fields and annotations:
- `FullName`: Required, 2–60 characters
- `Email`: Required, valid email format
- `Password`: Required, min 8 characters, displayed as Password type
- `ConfirmPassword`: Must match `Password`
- `DateOfBirth`: Must be at least 18 years ago (custom validator)
- `PhoneNumber`: Optional, but if provided must be valid phone format
- `AgreeToTerms`: Required, must be `true` (hint: `[Range(typeof(bool), "true", "true")]`)

Validate these objects and print errors:
1. All fields valid
2. ConfirmPassword doesn't match
3. Age under 18
4. Email invalid

**Expected output:**
```
Obj 1 (valid): 0 errors
Obj 2 (password mismatch): 1 error — Passwords do not match
Obj 3 (underage): 1 error — You must be at least 18 years old
Obj 4 (bad email): 1 error — Please enter a valid email address
```

---

## Exercise 2 — IValidatableObject for Date Range

**Task:** Create an `EventViewModel` with:
- `EventName`: Required, 3–100 chars
- `StartDate`: Required
- `EndDate`: Required
- `MaxAttendees`: Required, 1–10000
- `TicketPrice`: 0–9999.99

Implement `IValidatableObject` with these cross-field rules:
1. EndDate must be after StartDate
2. If TicketPrice > 0 and MaxAttendees < 10, error: "Paid events need at least 10 attendees"
3. Events can't be more than 1 year long

Test with valid and various invalid combinations.

---

## Exercise 3 — ViewModel vs Domain Model

**Task:** Given this domain model (don't modify it):
```csharp
public class Product {
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }
    public string CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }   // soft delete
}
```

Create these separate ViewModels:
- `CreateProductViewModel`: fields user can set when creating
- `EditProductViewModel`: fields user can modify (not Id, not CreatedAt, not CreatedByUserId, not IsDeleted)
- `ProductListItemViewModel`: flattened view for a list row (no navigation properties, formatted strings)

Then write a method `MapToProduct(CreateProductViewModel vm, string userId) → Product` that creates a domain model from the ViewModel.

---

## Exercise 4 — Custom Validator: Allowed Email Domains

**Task:** Create a custom attribute `[AllowedEmailDomain("company.com", "partner.org")]` that validates an email belongs to one of the allowed domains.

Test it on a `TeamMemberViewModel.WorkEmail` field.

**Expected output:**
```
alice@company.com → VALID
bob@partner.org   → VALID
carol@gmail.com   → INVALID: Email must be from: company.com, partner.org
```

**Hint:** Split the email on `@`, take the second part, check against allowed domains.

---

## Exercise 5 — Full CRUD Model Chain

**Task:** Build the complete model chain for a Blog Post system:
1. Domain model `BlogPost` with all fields (Id, Title, Content, AuthorId, PublishedAt, IsPublished, etc.)
2. `CreateBlogPostViewModel` — what the author fills in (Title, Content, Tags)
3. `EditBlogPostViewModel` — what can be changed after publishing (Title, Content only)
4. `BlogPostSummaryViewModel` — for list page (Title, Author name, Date, excerpt of 100 chars)
5. `BlogPostDetailViewModel` — for detail page (everything including comments count)

Write mapping functions (manual, no AutoMapper) to go from domain model to each ViewModel.

**Expected output:**
```
Domain → CreateVM → domain task created with AuthorId set
Domain → Summary: 'Getting Started with C#' by Alice (Jun 01) — 'C# is a modern...'
Domain → Detail: 'Getting Started with C#', 2 comments, Published: true
```
