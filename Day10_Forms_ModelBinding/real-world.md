# Day 10 — Real-World Context: Forms & Model Binding in Production

## Model Binding in API Context

The same model binding applies to JSON APIs (Day 13). The binder reads from the request body instead of form fields:

```csharp
// MVC form — binder reads application/x-www-form-urlencoded
[HttpPost]
public async Task<IActionResult> Create([FromForm] CreateTaskViewModel vm) { ... }

// API endpoint — binder reads application/json
[HttpPost]
public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto) { ... }
```

Both use the same model binding infrastructure — just different content types.

---

## Complex Model Binding — Nested Objects

```csharp
public class OrderViewModel
{
    public string CustomerName { get; set; } = "";
    public AddressViewModel ShippingAddress { get; set; } = new();
    public List<OrderLineViewModel> Lines { get; set; } = new();
}

public class AddressViewModel
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string ZipCode { get; set; } = "";
}
```

```html
<!-- Nested object binding via dot notation -->
<input name="CustomerName" />
<input name="ShippingAddress.Street" />
<input name="ShippingAddress.City" />

<!-- Collection binding via index -->
<input name="Lines[0].ProductId" value="5" />
<input name="Lines[0].Quantity" value="2" />
<input name="Lines[1].ProductId" value="8" />
<input name="Lines[1].Quantity" value="1" />
```

MVC binds these to the nested objects automatically.

---

## File Upload Binding

```csharp
public class TaskWithAttachmentViewModel
{
    [Required] public string Title { get; set; } = "";
    public IFormFile? Attachment { get; set; }  // file upload
}

[HttpPost]
public async Task<IActionResult> Create(TaskWithAttachmentViewModel vm)
{
    if (vm.Attachment != null && vm.Attachment.Length > 0)
    {
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(vm.Attachment.FileName)}";
        var path = Path.Combine(_env.WebRootPath, "uploads", fileName);
        using var stream = System.IO.File.Create(path);
        await vm.Attachment.CopyToAsync(stream);
        task.AttachmentUrl = $"/uploads/{fileName}";
    }
}
```

```html
<!-- Form must use multipart/form-data for file uploads -->
<form asp-action="Create" method="post" enctype="multipart/form-data">
    <input asp-for="Title" />
    <input asp-for="Attachment" type="file" accept=".pdf,.docx" />
    <button type="submit">Upload</button>
</form>
```

---

## TempData for Multi-Step Wizards

TempData works beyond single redirects if you explicitly "keep" it:

```csharp
// Step 1 controller
TempData["Step1Data"] = JsonSerializer.Serialize(step1Vm);
TempData.Keep("Step1Data");  // keeps it for the next request too
return RedirectToAction("Step2");

// Step 2 controller
var step1Data = JsonSerializer.Deserialize<Step1ViewModel>(TempData["Step1Data"]!.ToString()!);
TempData.Keep("Step1Data");  // keep for step 3
return View(step2Vm);

// Step 3 controller — finally use and discard
var step1 = JsonSerializer.Deserialize<Step1ViewModel>(TempData["Step1Data"]!.ToString()!);
// Save everything to DB
```

---

## Hidden Fields for State in Forms

```razor
@* Pass server-side data back through the form without showing it *@
<form asp-action="Edit" method="post">
    @Html.AntiForgeryToken()

    @* Hidden fields — sent with POST but not visible to user *@
    <input asp-for="Id" type="hidden" />
    <input asp-for="CreatedAt" type="hidden" />
    <input asp-for="UserId" type="hidden" />
    @* WARNING: users can modify hidden fields via browser DevTools!
       Never trust hidden fields for security-sensitive data.
       Always reload from DB and re-validate server-side. *@

    <input asp-for="Title" class="form-control" />
    <button type="submit">Save</button>
</form>
```

---

## Connecting to Future Days

- **Day 11:** Login/Register forms are still model binding — `LoginViewModel` gets bound from the login form fields. The difference is the action uses `SignInManager` instead of `_db.Tasks.Add()`.
- **Day 13:** When building a REST API, the client sends JSON. `[FromBody]` + `[ApiController]` auto-validates and returns `400 Bad Request` when `ModelState.IsValid` is false — same principle, different output format.
- **Day 15:** The capstone Create/Edit forms use everything from today: Tag Helpers, AntiForgery, TempData flash messages, [Bind] protection.
