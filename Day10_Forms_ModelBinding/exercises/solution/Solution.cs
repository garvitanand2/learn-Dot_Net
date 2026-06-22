// Day 10 — Forms & Model Binding Solutions (Reference Code)

Console.WriteLine("── Day 10 Solutions: Forms & Model Binding Code Reference ──\n");

// ── SOLUTION 2 — Contact Form (Console simulation) ────────────────────────────
Console.WriteLine("=== SOLUTION 2: Contact Form Simulation ===");

var contactVm = new ContactViewModel
{
    Name     = "Alice Johnson",
    Email    = "alice@example.com",
    Subject  = "Question about pricing",
    Message  = "Hi, I'd like to know more about your enterprise plan.",
    Priority = "Medium"
};

// Validate
var errors = ValidateContact(contactVm);
if (errors.Count == 0)
{
    // Serialize to TempData (in real MVC: TempData["ContactSubmission"] = JsonSerializer.Serialize(vm))
    string serialized = $"{{Name:{contactVm.Name},Email:{contactVm.Email},Subject:{contactVm.Subject},Priority:{contactVm.Priority}}}";
    Console.WriteLine("Contact submitted successfully!");
    Console.WriteLine("Stored in TempData:");
    Console.WriteLine($"  {serialized}");
    Console.WriteLine("Redirecting to /Contact/Confirmation...");
    Console.WriteLine("\n[Confirmation page reads from TempData]");
    Console.WriteLine($"  Thank you, {contactVm.Name}! We received your '{contactVm.Priority}' priority message.");
}

// ── SOLUTION 5 — CSRF Demonstration ──────────────────────────────────────────
Console.WriteLine("\n=== SOLUTION 5: CSRF Attack Simulation ===");

string serverToken = "CfDJ8ValidTokenFromServer1234";

void SimulateDeleteRequest(string? submittedToken, string source)
{
    bool tokenValid = submittedToken == serverToken;
    Console.WriteLine($"\nRequest from {source}:");
    Console.WriteLine($"  Token: {submittedToken ?? "(none)"}");
    if (tokenValid)
        Console.WriteLine("  ✓ [ValidateAntiForgeryToken] PASSED → Task deleted");
    else
        Console.WriteLine("  ✗ [ValidateAntiForgeryToken] FAILED → 400 Bad Request");
}

SimulateDeleteRequest(serverToken,  "Your app's form   ");  // legitimate
SimulateDeleteRequest(null,          "Attacker's website");  // CSRF attack
SimulateDeleteRequest("FakeToken",   "Attacker's website");  // forged token

Console.WriteLine("\n── Full MVC Code Reference ──");
Console.WriteLine(@"
// ── SOLUTION 1 — Complete Create Form ────────────────────────────────────────

// Views/Tasks/Create.cshtml
@model CreateTaskViewModel
@{ViewData[""Title""] = ""Create Task"";}

<h1>New Task</h1>
<form asp-action=""Create"" method=""post"">
    @Html.AntiForgeryToken()
    <div asp-validation-summary=""ModelOnly"" class=""text-danger""></div>

    <div class=""mb-3"">
        <label asp-for=""Title"" class=""form-label""></label>
        <input asp-for=""Title"" class=""form-control"" autofocus />
        <span asp-validation-for=""Title"" class=""text-danger""></span>
    </div>

    <div class=""mb-3"">
        <label asp-for=""Description"" class=""form-label""></label>
        <textarea asp-for=""Description"" class=""form-control"" rows=""3""></textarea>
        <span asp-validation-for=""Description"" class=""text-danger""></span>
    </div>

    <div class=""row"">
        <div class=""col-md-4 mb-3"">
            <label asp-for=""Priority"" class=""form-label""></label>
            <select asp-for=""Priority"" class=""form-select"">
                <option value=""1"">Low</option>
                <option value=""2"" selected>Medium</option>
                <option value=""3"">High</option>
                <option value=""4"">Critical</option>
                <option value=""5"">Blocker</option>
            </select>
        </div>
        <div class=""col-md-4 mb-3"">
            <label asp-for=""DueDate"" class=""form-label""></label>
            <input asp-for=""DueDate"" class=""form-control"" type=""date"" />
        </div>
        <div class=""col-md-4 mb-3"">
            <label asp-for=""CategoryId"" class=""form-label"">Category</label>
            <select asp-for=""CategoryId"" class=""form-select"" asp-items=""ViewBag.Categories"">
                <option value="""">-- None --</option>
            </select>
        </div>
    </div>

    <div class=""form-check mb-3"">
        <input asp-for=""IsCompleted"" class=""form-check-input"" />
        <label asp-for=""IsCompleted"" class=""form-check-label"">Mark as completed</label>
    </div>

    <button type=""submit"" class=""btn btn-primary"">Create Task</button>
    <a asp-action=""Index"" class=""btn btn-secondary ms-2"">Cancel</a>
</form>
@section Scripts { <partial name=""_ValidationScriptsPartial"" /> }

// Controllers/TasksController.cs — POST Create
[HttpPost("""")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(CreateTaskViewModel vm)
{
    if (!ModelState.IsValid) {
        ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), ""Id"", ""Name"");
        return View(vm);
    }
    var task = new TaskItem {
        Title = vm.Title, Description = vm.Description,
        Priority = vm.Priority, DueDate = vm.DueDate,
        IsCompleted = vm.IsCompleted, CategoryId = vm.CategoryId,
        UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        CreatedAt = DateTime.UtcNow
    };
    _db.Tasks.Add(task);
    await _db.SaveChangesAsync();
    TempData[""Success""] = $""Task '{task.Title}' created!"";
    return RedirectToAction(nameof(Index));
}
");

Console.WriteLine("\n✓ All Day 10 exercises complete!");

class ContactViewModel
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public string Priority { get; set; } = "Medium";
}

static List<string> ValidateContact(ContactViewModel vm)
{
    var errors = new List<string>();
    if (string.IsNullOrWhiteSpace(vm.Name))    errors.Add("Name is required");
    if (string.IsNullOrWhiteSpace(vm.Email))   errors.Add("Email is required");
    if (string.IsNullOrWhiteSpace(vm.Message)) errors.Add("Message is required");
    return errors;
}
