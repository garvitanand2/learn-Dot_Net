// Day 09 — EF Core CRUD Solutions (Controller Code Reference)

Console.WriteLine("── Day 09 Solutions: EF Core CRUD Controller Code ──\n");
Console.WriteLine(@"
// ── SOLUTION 1 — Complete TasksController ────────────────────────────────────
[Route(""tasks"")]
public class TasksController : Controller
{
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    [HttpGet("""")]
    public async Task<IActionResult> Index()
    {
        var tasks = await _db.Tasks
            .Include(t => t.Category)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
        return View(tasks);
    }

    [HttpGet(""{id:int}"")]
    public async Task<IActionResult> Details(int id)
    {
        var task = await _db.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        return task is null ? NotFound() : View(task);
    }

    [HttpGet(""create"")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View();
    }

    [HttpPost("""")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(""Title,Description,Priority,DueDate,CategoryId"")] TaskItem model)
    {
        if (!ModelState.IsValid) {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            return View(model);
        }
        model.CreatedAt = DateTime.UtcNow;
        _db.Tasks.Add(model);
        await _db.SaveChangesAsync();
        TempData[""Success""] = $""'{model.Title}' created!"";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet(""{id:int}/edit"")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View(task);
    }

    [HttpPost(""{id:int}/edit"")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(""Id,Title,Description,Priority,IsCompleted,DueDate,CategoryId"")] TaskItem model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            return View(model);
        }
        var existing = await _db.Tasks.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Title = model.Title; existing.Description = model.Description;
        existing.Priority = model.Priority; existing.IsCompleted = model.IsCompleted;
        existing.DueDate = model.DueDate; existing.CategoryId = model.CategoryId;
        existing.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""{id:int}/delete"")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        TempData[""Success""] = ""Task deleted."";
        return RedirectToAction(nameof(Index));
    }

    // ── SOLUTION 2 & 3 — Filtering + Pagination ──────────────────────────────
    [HttpGet("""")]   // override the first Index with this
    public async Task<IActionResult> Index(string? status, int? priority, int? categoryId, string? sort, int page = 1)
    {
        const int pageSize = 5;
        var query = _db.Tasks.Include(t => t.Category).AsQueryable();

        if (status == ""pending"")   query = query.Where(t => !t.IsCompleted);
        if (status == ""completed"") query = query.Where(t => t.IsCompleted);
        if (priority.HasValue)      query = query.Where(t => t.Priority == priority);
        if (categoryId.HasValue)    query = query.Where(t => t.CategoryId == categoryId);

        query = sort switch {
            ""priority"" => query.OrderByDescending(t => t.Priority),
            ""title""    => query.OrderBy(t => t.Title),
            _            => query.OrderByDescending(t => t.CreatedAt)
        };

        int totalCount = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var tasks = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.CurrentPage = page; ViewBag.TotalPages = totalPages; ViewBag.TotalCount = totalCount;
        ViewBag.Status = status; ViewBag.Sort = sort;
        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View(tasks);
    }

    // ── SOLUTION 4 — Batch Operations ────────────────────────────────────────
    [HttpPost(""complete-all"")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteAll()
    {
        // EF Core 7+: ExecuteUpdateAsync
        await _db.Tasks.Where(t => !t.IsCompleted)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsCompleted, true)
                                      .SetProperty(t => t.UpdatedAt, DateTime.UtcNow));
        TempData[""Success""] = ""All tasks marked complete."";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost(""delete-completed"")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCompleted()
    {
        await _db.Tasks.Where(t => t.IsCompleted).ExecuteDeleteAsync();
        TempData[""Success""] = ""Completed tasks deleted."";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet(""overdue"")]
    public async Task<IActionResult> Overdue()
    {
        var overdue = await _db.Tasks
            .Include(t => t.Category)
            .Where(t => !t.IsCompleted && t.DueDate < DateTime.Today)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
        return View(""Index"", overdue);
    }
}

// ── SOLUTION 5 — CategoryController with Include ──────────────────────────────
public class CategoriesController : Controller
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .Include(c => c.Tasks)
            .Select(c => new CategorySummaryViewModel {
                Id = c.Id,
                Name = c.Name,
                TotalCount = c.Tasks.Count,
                CompletedCount = c.Tasks.Count(t => t.IsCompleted)
            })
            .ToListAsync();
        return View(categories);
    }

    public async Task<IActionResult> Details(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Tasks)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();

        var vm = new CategoryDetailViewModel {
            Category = category,
            CompletedTasks = category.Tasks.Where(t => t.IsCompleted).ToList(),
            PendingTasks   = category.Tasks.Where(t => !t.IsCompleted).ToList()
        };
        return View(vm);
    }
}
");

Console.WriteLine("\n✓ All Day 09 exercises complete!");
Console.WriteLine("Copy the controller code into your MVC project.");
