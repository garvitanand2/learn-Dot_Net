// Day 03 — Advanced Collections & LINQ Solutions

// ── SOLUTION 1 — Student Grade Analysis ──────────────────────────────────────
Console.WriteLine("── Exercise 1: Student Grade Analysis ──");

var students = new List<(string Name, int Score)> {
    ("Alice", 92), ("Bob", 58), ("Carol", 85),
    ("Dave", 73), ("Eve", 96), ("Frank", 61)
};

var honors  = students.Where(s => s.Score >= 80).ToList();
var topscorer = students.MaxBy(s => s.Score);
double avg  = students.Average(s => s.Score);
var ranked  = students.OrderByDescending(s => s.Score).ToList();
var groups  = students.GroupBy(s => s.Score >= 60 ? "Pass" : "Fail");

Console.Write("Honors (>=80): ");
Console.WriteLine(string.Join(", ", honors.Select(s => $"{s.Name} ({s.Score})")));
Console.WriteLine($"Top scorer: {topscorer.Name} ({topscorer.Score})");
Console.WriteLine($"Class average: {avg}");
Console.Write("Ranked: ");
Console.WriteLine(string.Join(" > ", ranked.Select(s => $"{s.Name}({s.Score})")));
foreach (var g in groups)
    Console.WriteLine($"{g.Key}: {g.Count()}");

// ── SOLUTION 2 — Inventory Dictionary ────────────────────────────────────────
Console.WriteLine("\n── Exercise 2: Inventory Dictionary ──");

var inventory = new Dictionary<string, int>
{
    ["Apple"] = 80, ["Banana"] = 80, ["Cherry"] = 45,
    ["Mango"] = 20, ["Dragonfruit"] = 10
};

// Restock Banana
inventory["Banana"] += 50;

// Sell
int sold = 10;
inventory["Dragonfruit"] = Math.Max(0, inventory["Dragonfruit"] - sold);

Console.WriteLine("=== Inventory ===");
foreach (var (item, qty) in inventory.OrderByDescending(kv => kv.Value))
{
    string status = qty == 0 ? " [OUT OF STOCK]" : "";
    Console.WriteLine($"{item,-12}: {qty}{status}");
}

var outOfStock = inventory.Where(kv => kv.Value == 0).Select(kv => kv.Key).ToList();
Console.WriteLine($"\nOut of stock: {string.Join(", ", outOfStock)}");

// ── SOLUTION 3 — LINQ Chaining ───────────────────────────────────────────────
Console.WriteLine("\n── Exercise 3: LINQ Chaining ──");

record Product(string Name, decimal Price, string Category, int Stock);
var products = new List<Product> {
    new("Laptop", 1200m, "Electronics", 5),
    new("USB Hub", 25m, "Electronics", 50),
    new("Novel", 12m, "Books", 100),
    new("Textbook", 65m, "Books", 0),
    new("Headphones", 89m, "Electronics", 12),
    new("Notebook", 8m, "Stationery", 200),
    new("Pen Set", 15m, "Stationery", 80),
    new("Webcam", 99m, "Electronics", 3),
    new("Dictionary", 28m, "Books", 30),
};

var report = products
    .Where(p => p.Stock > 0 && p.Price >= 10 && p.Price <= 200)
    .OrderBy(p => p.Category)
    .ThenBy(p => p.Price)
    .Take(5)
    .Select(p => $"[{p.Category}] {p.Name} — {p.Price:C} (Qty: {p.Stock})");

foreach (var line in report) Console.WriteLine(line);

// ── SOLUTION 4 — Generic Repository ──────────────────────────────────────────
Console.WriteLine("\n── Exercise 4: Generic Repository ──");

record TaskItem(string Title, bool IsCompleted);

class Repository<T>
{
    private List<T> _items = new();
    public int Count => _items.Count;
    public void Add(T item) => _items.Add(item);
    public void Remove(T item) => _items.Remove(item);
    public IEnumerable<T> GetAll() => _items.AsReadOnly();
    public IEnumerable<T> Find(Func<T, bool> predicate) => _items.Where(predicate);
}

var stringRepo = new Repository<string>();
stringRepo.Add("hello world");
stringRepo.Add("java programming");
stringRepo.Add("dotnet rocks");
Console.WriteLine($"String repo: {stringRepo.Count} items");

var taskRepo = new Repository<TaskItem>();
taskRepo.Add(new TaskItem("Buy groceries", true));
taskRepo.Add(new TaskItem("Write report", false));
var completed = taskRepo.Find(t => t.IsCompleted).Count();
Console.WriteLine($"Tasks repo: {taskRepo.Count} total, {completed} completed");

var withA = stringRepo.Find(s => s.Contains('a'));
Console.WriteLine($"Strings containing 'a': {string.Join(", ", withA)}");

// ── SOLUTION 5 — Sales Report ─────────────────────────────────────────────────
Console.WriteLine("\n── Exercise 5: Sales Report ──");

record Sale(string Product, string Category, decimal Amount, DateTime Date, string Region);

var today = DateTime.Today;
var sales = new List<Sale>
{
    new("Laptop Pro",  "Electronics", 1200m, today.AddDays(-1), "West"),
    new("Laptop Pro",  "Electronics", 1200m, today.AddDays(-3), "East"),
    new("Laptop Pro",  "Electronics", 1200m, today.AddDays(-5), "West"),
    new("Galaxy S24",  "Electronics", 700m,  today.AddDays(-1), "North"),
    new("Galaxy S24",  "Electronics", 700m,  today.AddDays(-2), "East"),
    new("Galaxy S24",  "Electronics", 700m,  today.AddDays(-4), "West"),
    new("AirPods",     "Electronics", 300m,  today.AddDays(-1), "West"),
    new("AirPods",     "Electronics", 300m,  today.AddDays(-2), "East"),
    new("AirPods",     "Electronics", 300m,  today.AddDays(-6), "North"),
    new("Clean Code",  "Books",       36m,   today.AddDays(-2), "East"),
    new("Clean Code",  "Books",       36m,   today.AddDays(-3), "North"),
    new("Refactoring", "Books",       45m,   today.AddDays(-1), "West"),
    new("Refactoring", "Books",       45m,   today.AddDays(-4), "East"),
    new("USB Hub",     "Electronics", 25m,   today.AddDays(-3), "North"),
    new("USB Hub",     "Electronics", 25m,   today.AddDays(-5), "West"),
};

// 1. By region
Console.WriteLine("\nBy Region:");
var byRegion = sales.GroupBy(s => s.Region)
    .Select(g => new { Region = g.Key, Total = g.Sum(s => s.Amount) })
    .OrderByDescending(x => x.Total);
foreach (var r in byRegion)
    Console.WriteLine($"  {r.Region,-6}: {r.Total:C}");

// 2. Top 3 products
Console.WriteLine("\nTop 3 Products:");
var topProducts = sales.GroupBy(s => s.Product)
    .Select(g => new { Product = g.Key, Revenue = g.Sum(s => s.Amount) })
    .OrderByDescending(x => x.Revenue)
    .Take(3);
int rank = 1;
foreach (var p in topProducts)
    Console.WriteLine($"  {rank++}. {p.Product,-14}: {p.Revenue:C}");

// 3. Category breakdown
Console.WriteLine("\nCategory Breakdown:");
var byCategory = sales.GroupBy(s => s.Category)
    .Select(g => new {
        Cat = g.Key,
        Count = g.Count(),
        Total = g.Sum(s => s.Amount),
        Avg = g.Average(s => s.Amount)
    });
foreach (var c in byCategory)
    Console.WriteLine($"  {c.Cat,-12}: {c.Count} sales, {c.Total:C} total, {c.Avg:C} avg");

// 4. Best day
var bestDay = sales.GroupBy(s => s.Date.Date)
    .Select(g => new { Day = g.Key, Total = g.Sum(s => s.Amount) })
    .MaxBy(x => x.Total);
Console.WriteLine($"\nBest Day: {bestDay?.Day:MMM dd} — {bestDay?.Total:C}");

Console.WriteLine("\n✓ All Day 03 exercises complete!");
