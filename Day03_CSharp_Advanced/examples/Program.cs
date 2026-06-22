// Day 03 — C# Advanced: Collections, LINQ & Generics
// Run: dotnet new console -n Day03 --force && cd Day03
//      (copy this file as Program.cs) && dotnet run

// ── Setup: Shared Data ───────────────────────────────────────────────────────
var products = new List<Product>
{
    new(1, "Laptop Pro",      1299.99m, "Electronics", 15),
    new(2, "Clean Code",      35.99m,  "Books",        50),
    new(3, "Galaxy S24",      799.00m, "Electronics",  8),
    new(4, "Wireless Mouse",  29.99m,  "Electronics",  100),
    new(5, "Design Patterns", 45.99m,  "Books",        30),
    new(6, "iPad Mini",       499.00m, "Electronics",  20),
    new(7, "Headphones",      149.99m, "Electronics",  0),
    new(8, "Python Crash",    28.99m,  "Books",        75),
};

// ── EXAMPLE 1 — List Operations ──────────────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: List<T> Operations ===");

var wishlist = new List<string> { "Laptop Pro", "Headphones" };
wishlist.Add("iPad Mini");
wishlist.Insert(0, "AirPods");  // at the front
wishlist.Remove("Headphones");

Console.WriteLine($"Wishlist ({wishlist.Count} items):");
foreach (var item in wishlist)
    Console.Write($"  {item}");
Console.WriteLine();

Console.WriteLine($"Contains Laptop Pro: {wishlist.Contains("Laptop Pro")}");
Console.WriteLine($"AirPods index: {wishlist.IndexOf("AirPods")}");

// ── EXAMPLE 2 — Dictionary ───────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Dictionary<K,V> ===");

var categoryCounts = new Dictionary<string, int>();
foreach (var p in products)
{
    if (categoryCounts.ContainsKey(p.Category))
        categoryCounts[p.Category]++;
    else
        categoryCounts[p.Category] = 1;
}

// LINQ shortcut for above:
var categoryCountsLinq = products
    .GroupBy(p => p.Category)
    .ToDictionary(g => g.Key, g => g.Count());

foreach (var (category, count) in categoryCountsLinq)
    Console.WriteLine($"  {category}: {count} products");

// Safe access
if (categoryCountsLinq.TryGetValue("Books", out int bookCount))
    Console.WriteLine($"Books in catalog: {bookCount}");

// ── EXAMPLE 3 — WHERE, SELECT, ORDER BY ──────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: LINQ Filtering & Sorting ===");

// Filter
var affordable = products.Where(p => p.Price < 50).ToList();
Console.WriteLine($"\nAffordable (< $50): {affordable.Count} items");
foreach (var p in affordable)
    Console.WriteLine($"  {p.Name}: {p.Price:C}");

// Project
var namePrice = products
    .OrderBy(p => p.Price)
    .Select(p => $"{p.Name,-20} {p.Price:C}")
    .ToList();

Console.WriteLine("\nAll products (sorted by price):");
foreach (var line in namePrice) Console.WriteLine($"  {line}");

// Compound sort
var sortedProducts = products
    .OrderBy(p => p.Category)
    .ThenBy(p => p.Price)
    .ToList();
Console.WriteLine("\nSorted by category then price:");
foreach (var p in sortedProducts)
    Console.WriteLine($"  [{p.Category}] {p.Name}: {p.Price:C}");

// ── EXAMPLE 4 — FIRST, ANY, COUNT, SUM ───────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Aggregates & Finding ===");

var mostExpensive = products.MaxBy(p => p.Price);
var cheapest = products.MinBy(p => p.Price);
decimal totalValue = products.Sum(p => p.Price * p.StockQty);
double avgPrice = (double)products.Average(p => p.Price);

Console.WriteLine($"Most expensive: {mostExpensive?.Name} ({mostExpensive?.Price:C})");
Console.WriteLine($"Cheapest: {cheapest?.Name} ({cheapest?.Price:C})");
Console.WriteLine($"Total inventory value: {totalValue:C}");
Console.WriteLine($"Average price: {avgPrice:F2}");

bool hasOutOfStock = products.Any(p => p.StockQty == 0);
bool allHavePrice  = products.All(p => p.Price > 0);
int electronics    = products.Count(p => p.Category == "Electronics");

Console.WriteLine($"Has out-of-stock: {hasOutOfStock}");
Console.WriteLine($"All have price: {allHavePrice}");
Console.WriteLine($"Electronics count: {electronics}");

// FirstOrDefault — safe lookup
var headphones = products.FirstOrDefault(p => p.Name == "Headphones");
Console.WriteLine($"Headphones in stock: {headphones?.StockQty ?? 0}");

// ── EXAMPLE 5 — Chained LINQ (Real MVC Pattern) ──────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Chained LINQ ===");

// "Show page 1 of in-stock electronics, sorted by price desc, top 3"
var pagedElectronics = products
    .Where(p => p.Category == "Electronics" && p.StockQty > 0)
    .OrderByDescending(p => p.Price)
    .Take(3)
    .Select(p => new {
        p.Name,
        p.Price,
        p.StockQty,
        Label = p.StockQty < 10 ? "Low Stock" : "In Stock"
    });

Console.WriteLine("Top 3 in-stock electronics:");
foreach (var item in pagedElectronics)
    Console.WriteLine($"  {item.Name}: {item.Price:C} [{item.Label}]");

// GroupBy with aggregate
Console.WriteLine("\nCategory summary:");
var summary = products
    .GroupBy(p => p.Category)
    .Select(g => new {
        Category = g.Key,
        Count = g.Count(),
        TotalStock = g.Sum(p => p.StockQty),
        AvgPrice = g.Average(p => p.Price)
    })
    .OrderByDescending(x => x.Count);

foreach (var s in summary)
    Console.WriteLine($"  {s.Category}: {s.Count} items, {s.TotalStock} units, avg {s.AvgPrice:C}");

// ── EXAMPLE 6 — Generics ─────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 6: Generics ===");

// Generic stack
var history = new SimpleStack<string>();
history.Push("Home");
history.Push("Products");
history.Push("Laptop Details");
Console.WriteLine($"Current page: {history.Peek()}");
history.Pop();
Console.WriteLine($"Back to: {history.Peek()}");

// Generic pair
var pair1 = new Pair<string, int>("Alice", 95);
var pair2 = new Pair<string, decimal>("Price", 299.99m);
Console.WriteLine($"Student: {pair1.First} scored {pair1.Second}");
Console.WriteLine($"Label: {pair2.First} = {pair2.Second:C}");

// Generic method
static (T min, T max) MinMax<T>(IEnumerable<T> source) where T : IComparable<T>
{
    var sorted = source.OrderBy(x => x).ToList();
    return (sorted.First(), sorted.Last());
}

var (minPrice, maxPrice) = MinMax(products.Select(p => p.Price));
Console.WriteLine($"Price range: {minPrice:C} — {maxPrice:C}");

// ── EXAMPLE 7 — Extension Methods ────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 7: Extension Methods ===");

string title = "the art of clean code";
Console.WriteLine(title.ToTitleCase());       // The Art Of Clean Code
Console.WriteLine("  hello world  ".Squish()); // hello world

decimal price = 99.99m;
Console.WriteLine($"With 15% tax: {price.WithTax(15):C}"); // $114.99

var nums = new List<int> { 5, 1, 8, 2, 9, 3 };
Console.WriteLine($"Median: {nums.Median()}");  // 5 (middle value when sorted)

Console.WriteLine("\n✓ Day 03 complete!");

// ── Supporting Types ─────────────────────────────────────────────────────────
record Product(int Id, string Name, decimal Price, string Category, int StockQty);

class SimpleStack<T>
{
    private List<T> _items = new();
    public void Push(T item) => _items.Add(item);
    public T Pop() { var top = _items[^1]; _items.RemoveAt(_items.Count - 1); return top; }
    public T Peek() => _items[^1];
    public int Count => _items.Count;
}

class Pair<TFirst, TSecond>
{
    public TFirst First { get; }
    public TSecond Second { get; }
    public Pair(TFirst first, TSecond second) { First = first; Second = second; }
}

// Extension methods must be in static class
static class StringExtensions
{
    public static string ToTitleCase(this string s)
        => string.Join(" ", s.Split(' ').Select(w => char.ToUpper(w[0]) + w[1..]));

    public static string Squish(this string s)
        => string.Join(" ", s.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}

static class DecimalExtensions
{
    public static decimal WithTax(this decimal price, decimal taxPercent)
        => price * (1 + taxPercent / 100m);
}

static class ListExtensions
{
    public static double Median(this List<int> list)
    {
        var sorted = list.OrderBy(x => x).ToList();
        int n = sorted.Count;
        return n % 2 == 0
            ? (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0
            : sorted[n / 2];
    }
}
