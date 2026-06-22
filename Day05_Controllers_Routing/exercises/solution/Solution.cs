// Day 05 — Controllers & Routing: Console Simulation of Solutions
// For real web solutions, see the MVC project code below each section.

// ── SOLUTION 1 — Route Table ──────────────────────────────────────────────────
Console.WriteLine("── Exercise 1: Blog Route Table ──\n");

var routeTable = new[]
{
    ("GET",  "/posts",                      "PostsController",      "Index",   "List published posts"),
    ("GET",  "/posts/{id:int}",             "PostsController",      "Details", "Single post"),
    ("GET",  "/posts/create",               "PostsController",      "Create",  "Show create form"),
    ("POST", "/posts",                      "PostsController",      "Create",  "Submit create form"),
    ("GET",  "/posts/{id:int}/edit",        "PostsController",      "Edit",    "Show edit form"),
    ("POST", "/posts/{id:int}/edit",        "PostsController",      "Edit",    "Submit edit"),
    ("POST", "/posts/{id:int}/delete",      "PostsController",      "Delete",  "Delete post"),
    ("GET",  "/posts/tag/{tag}",            "PostsController",      "ByTag",   "Posts by tag"),
    ("GET",  "/posts?q=linq",               "PostsController",      "Index",   "Search via query string"),
    ("GET",  "/admin/posts",                "AdminPostsController", "Index",   "All posts incl. drafts"),
};

Console.WriteLine($"{"URL",-35} {"Method",-6} {"Controller",-22} {"Action",-9} Notes");
Console.WriteLine(new string('-', 100));
foreach (var (method, url, controller, action, notes) in routeTable)
    Console.WriteLine($"{url,-35} {method,-6} {controller,-22} {action,-9} {notes}");

// ── SOLUTION 2 & 3 — MVC Controller Code (for reference) ─────────────────────
Console.WriteLine("\n── Exercise 2 & 3: Controller code (in real MVC project) ──");
Console.WriteLine(@"
// BooksController.cs
[Route(""books"")]
public class BooksController : Controller
{
    private static List<Book> _books = new() {
        new Book(1, ""Clean Code"", ""Robert Martin"", 2008, 35.99m),
        new Book(2, ""C# in Depth"", ""Jon Skeet"",    2019, 45.00m),
    };

    [HttpGet("""")]
    public IActionResult Index() => View(_books);

    [HttpGet(""{id:int}"")]
    public IActionResult Details(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        return book is null ? NotFound() : View(book);
    }

    [HttpGet(""create"")]
    public IActionResult Create() => View();

    [HttpPost("""")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Book model)
    {
        if (!ModelState.IsValid) return View(model);
        model.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
        _books.Add(model);
        TempData[""Success""] = $""'{model.Title}' added."";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""{id:int}/delete"")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is not null) _books.Remove(book);
        return RedirectToAction(nameof(Index));
    }
}

// ProductsController.cs — attribute routing only
[Route(""catalog"")]
public class ProductsController : Controller
{
    private static List<Product> _products = new() { /* ... */ };

    [HttpGet("""")]
    public IActionResult Index() => View(_products);

    [HttpGet(""{id:int}"")]
    public IActionResult Details(int id)
    {
        var p = _products.FirstOrDefault(x => x.Id == id);
        return p is null ? NotFound() : View(p);
    }

    [HttpGet(""category/{name}"")]
    public IActionResult ByCategory(string name)
    {
        var filtered = _products.Where(p => p.Category.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
        return View(""Index"", filtered);
    }

    [HttpGet(""search"")]
    public IActionResult Search(string? q, decimal? maxPrice)
    {
        var results = _products.AsEnumerable();
        if (!string.IsNullOrEmpty(q))    results = results.Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
        if (maxPrice.HasValue)           results = results.Where(p => p.Price <= maxPrice);
        return View(""Index"", results.ToList());
    }
}
");

// ── SOLUTION 5 — Filter Logic Simulation ─────────────────────────────────────
Console.WriteLine("── Exercise 5: Query String Filtering Simulation ──");

var allTasks = new List<TaskItem>
{
    new(1,  "Buy groceries",       false, "low"),
    new(2,  "Write unit tests",    false, "high"),
    new(3,  "Deploy app",          true,  "high"),
    new(4,  "Review PR",           false, "medium"),
    new(5,  "Team meeting",        true,  "medium"),
    new(6,  "Fix bug #123",        false, "high"),
    new(7,  "Update docs",         true,  "low"),
    new(8,  "Upgrade dependencies",false, "medium"),
    new(9,  "Security audit",      false, "high"),
    new(10, "Refactor module",     false, "medium"),
};

void SimulateIndex(string? filter = null, string? priority = null, int page = 1)
{
    var q = allTasks.AsEnumerable();
    if (filter == "pending")   q = q.Where(t => !t.IsCompleted);
    if (filter == "completed") q = q.Where(t => t.IsCompleted);
    if (priority != null)      q = q.Where(t => t.Priority == priority);

    var paged = q.Skip((page - 1) * 5).Take(5).ToList();

    Console.WriteLine($"\n  filter={filter ?? "all"}, priority={priority ?? "any"}, page={page} → {paged.Count} results:");
    foreach (var t in paged)
        Console.WriteLine($"    [{t.Id}] {t.Title,-25} ({t.Priority}) {(t.IsCompleted ? "✓" : "○")}");
}

SimulateIndex();
SimulateIndex(filter: "pending");
SimulateIndex(filter: "pending", priority: "high");
SimulateIndex(page: 2);

record TaskItem(int Id, string Title, bool IsCompleted, string Priority);

Console.WriteLine("\n✓ All Day 05 exercises complete!");
