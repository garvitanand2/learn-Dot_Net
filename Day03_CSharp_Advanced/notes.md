# Day 03 — C# Advanced: Collections, LINQ & Generics

**Time estimate:** 60–75 minutes  
**Daily goal:** Query and transform collections of objects using LINQ — the most used skill in every MVC action method.

---

## Why Collections and LINQ?

MVC controllers constantly work with lists: "get all tasks for user X", "find the 5 most recent orders", "filter products under $50". LINQ (Language Integrated Query) makes this feel like English. Without LINQ, you'd write nested for-loops everywhere.

> **Analogy:** LINQ is like Excel formulas for your code. Instead of writing a loop that manually filters a spreadsheet row by row, you write `WHERE price < 50 ORDER BY name` — but in C# with full type safety and IntelliSense.

---

## 1. Arrays

```csharp
// Declaration
int[] scores = { 85, 92, 78, 95, 88 };
string[] names = new string[3];   // fixed size, default values (null for string)
names[0] = "Alice";

// Common operations
Console.WriteLine(scores.Length);             // 5
Console.WriteLine(Array.Max(scores));         // 95 — static helper
Array.Sort(scores);                           // in-place sort
Array.Reverse(scores);                        // in-place reverse

// 2D array
int[,] matrix = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
Console.WriteLine(matrix[1, 0]);  // 3 (row 1, col 0)
```

Arrays have fixed size. For dynamic collections, use `List<T>`.

---

## 2. List<T>

```csharp
var fruits = new List<string>();
fruits.Add("apple");
fruits.Add("banana");
fruits.Add("cherry");
fruits.AddRange(new[] { "date", "elderberry" });

Console.WriteLine(fruits.Count);        // 5
Console.WriteLine(fruits[0]);           // apple
Console.WriteLine(fruits.Contains("banana")); // True

fruits.Remove("banana");               // removes first match
fruits.RemoveAt(0);                    // removes by index
fruits.Insert(0, "avocado");           // insert at index

// Initializer syntax
var numbers = new List<int> { 1, 2, 3, 4, 5 };

// Convert to array or back
string[] arr = fruits.ToArray();
List<string> backToList = arr.ToList();
```

---

## 3. Dictionary<TKey, TValue>

A key-value store. O(1) lookups by key.

```csharp
var inventory = new Dictionary<string, int>
{
    ["Apple"] = 50,
    ["Banana"] = 30,
    ["Cherry"] = 120
};

inventory["Mango"] = 15;          // add or update
inventory["Apple"] += 10;         // update existing

// Safe read
if (inventory.TryGetValue("Banana", out int count))
    Console.WriteLine($"Banana: {count}");  // 30

// Check existence
Console.WriteLine(inventory.ContainsKey("Mango")); // True

// Iterate
foreach (var (key, value) in inventory)
    Console.WriteLine($"{key}: {value}");

// Common properties
Console.WriteLine(inventory.Count);           // 4
var keys = inventory.Keys.ToList();
var values = inventory.Values.OrderByDescending(v => v).ToList();
```

---

## 4. LINQ — The Core Operations

LINQ works on any `IEnumerable<T>`. Every `List<T>`, array, and EF Core `DbSet<T>` supports it.

```csharp
var products = new List<Product>
{
    new Product(1, "Laptop",    1299.99m, "Electronics"),
    new Product(2, "Book",      15.99m,  "Education"),
    new Product(3, "Phone",     799.00m, "Electronics"),
    new Product(4, "Notebook",  4.99m,   "Education"),
    new Product(5, "Tablet",    499.00m, "Electronics"),
};

// WHERE — filter
var electronics = products.Where(p => p.Category == "Electronics").ToList();
// → Laptop, Phone, Tablet

// SELECT — project/transform
var names = products.Select(p => p.Name).ToList();
// → ["Laptop", "Book", "Phone", "Notebook", "Tablet"]

// SELECT with projection (anonymous object)
var summaries = products.Select(p => new { p.Name, p.Price, IsExpensive = p.Price > 500 });

// ORDER BY
var cheapest = products.OrderBy(p => p.Price).ToList();
var mostExpensive = products.OrderByDescending(p => p.Price).ToList();
var sorted = products.OrderBy(p => p.Category).ThenBy(p => p.Name).ToList();

// FIRST / SINGLE
var laptop = products.First(p => p.Name == "Laptop");         // throws if not found
var laptop2 = products.FirstOrDefault(p => p.Name == "Laptop"); // null if not found
// var only = products.Single(p => p.Id == 1);               // throws if 0 or 2+ found

// AGGREGATE
int count  = products.Count();                      // 5
int filtered = products.Count(p => p.Price > 100); // 3
decimal sum = products.Sum(p => p.Price);
decimal avg = products.Average(p => p.Price);
decimal max = products.Max(p => p.Price);
decimal min = products.Min(p => p.Price);

// ANY / ALL
bool hasExpensive = products.Any(p => p.Price > 1000);  // True
bool allHaveNames = products.All(p => p.Name.Length > 0); // True
bool isEmpty      = !products.Any();                      // False

// TAKE / SKIP (pagination)
var page2 = products.Skip(2).Take(2).ToList();  // items 3 and 4

// DISTINCT / GROUP BY
var categories = products.Select(p => p.Category).Distinct().ToList();
var byCategory = products.GroupBy(p => p.Category);
foreach (var group in byCategory)
{
    Console.WriteLine($"{group.Key}: {group.Count()} items, avg {group.Average(p => p.Price):C}");
}

// CONTAINS (for checking membership)
var ids = new[] { 1, 3, 5 };
var selected = products.Where(p => ids.Contains(p.Id)).ToList();
```

---

## 5. Chaining LINQ Operations

The real power: chain multiple operations together.

```csharp
// Find top 3 most expensive electronics, show name and formatted price
var top3 = products
    .Where(p => p.Category == "Electronics")
    .OrderByDescending(p => p.Price)
    .Take(3)
    .Select(p => new { p.Name, Display = $"{p.Name}: {p.Price:C}" })
    .ToList();

foreach (var item in top3)
    Console.WriteLine(item.Display);
// Laptop: $1,299.99
// Phone: $799.00
// Tablet: $499.00
```

---

## 6. Lambda Expressions

Lambdas are the anonymous functions used in LINQ. Format: `parameters => expression`.

```csharp
// Short lambda (expression body)
Func<int, int> square = x => x * x;
Console.WriteLine(square(5));  // 25

// Multi-parameter
Func<int, int, int> add = (a, b) => a + b;
Console.WriteLine(add(3, 4));  // 7

// Lambda with body
Func<string, bool> isLong = s =>
{
    return s.Length > 10;
};

// Action — lambda that returns void
Action<string> print = msg => Console.WriteLine(msg.ToUpper());
print("hello");  // HELLO

// Used in LINQ (lambda passed as argument)
products.Where(p => p.Price < 100).ToList();  // the p => p.Price < 100 is a lambda
```

---

## 7. Generics Basics

Generics let you write type-safe code without knowing the exact type in advance.

```csharp
// Generic class — works with any type T
public class Box<T>
{
    public T Content { get; set; }
    public Box(T content) { Content = content; }
    public T Open() => Content;
    public override string ToString() => $"Box<{typeof(T).Name}>: {Content}";
}

var intBox = new Box<int>(42);
var strBox = new Box<string>("Hello");
Console.WriteLine(intBox);  // Box<Int32>: 42
Console.WriteLine(strBox);  // Box<String>: Hello

// Generic method
static T Max<T>(T a, T b) where T : IComparable<T>
    => a.CompareTo(b) >= 0 ? a : b;

Console.WriteLine(Max(3, 7));       // 7
Console.WriteLine(Max("apple", "banana")); // banana

// Generic constraint — where T : class (only reference types)
// where T : new() (must have parameterless constructor)
// where T : SomeBaseClass (must inherit from SomeBaseClass)
```

---

## Key Takeaways

- `List<T>` is the go-to dynamic collection; use it over arrays for most MVC scenarios
- `Dictionary<K,V>` for fast key-based lookups (caching, lookup tables)
- LINQ is *deferred* — it builds a query but doesn't run it until you call `.ToList()`, `.First()`, etc.
- Core LINQ: `Where`, `Select`, `OrderBy`, `FirstOrDefault`, `Any`, `Count`, `Sum`, `GroupBy`
- Lambda syntax: `p => p.Price > 100` — reads as "for a given p, return true if Price > 100"
- Generics: `List<T>` IS a generic class — you've been using generics all along

---

**Tomorrow Preview:** Day 04 introduces ASP.NET MVC itself — what the pattern means, how a request flows through the framework, and how to create and run your first MVC project.
