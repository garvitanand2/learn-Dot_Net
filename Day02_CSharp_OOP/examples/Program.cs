// Day 02 — C# OOP: Complete Runnable Examples
// Run: dotnet new console -n Day02 --force && cd Day02
//      (copy this file as Program.cs) && dotnet run

// ── EXAMPLE 1 — Classes, Properties & Constructors ──────────────────────────
Console.WriteLine("=== EXAMPLE 1: Classes and Properties ===");

var book = new Book(1, "Clean Code", "Robert Martin", 35.99m);
Console.WriteLine(book.GetSummary());
Console.WriteLine($"Discounted: {book.GetDiscountedPrice(10):C}");

book.Price = 32.00m;
Console.WriteLine($"New price: {book.DisplayPrice}");

// Object initializer syntax
var book2 = new Book { Id = 2, Title = "C# in Depth", Price = 45.00m };
Console.WriteLine(book2.GetSummary());

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "Unknown";
    public DateTime PublishedAt { get; } = DateTime.UtcNow;  // read-only

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set => _price = value >= 0 ? value : throw new ArgumentException("Price cannot be negative");
    }

    public string DisplayPrice => $"{_price:C}";
    public bool IsExpensive => _price > 40;

    // Parameterized constructor
    public Book(int id, string title, string author, decimal price)
    {
        Id = id;
        Title = title;
        Author = author;
        Price = price;
    }

    // Parameterless constructor (for object initializer)
    public Book() { }

    public string GetSummary() => $"[{Id}] '{Title}' by {Author} — {DisplayPrice}";

    public decimal GetDiscountedPrice(decimal percentOff)
        => _price * (1 - percentOff / 100m);
}


// ── EXAMPLE 2 — Inheritance & Polymorphism ───────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Inheritance ===");

var shapes = new Shape[]
{
    new Circle(5),
    new Rectangle(4, 6),
    new Triangle(3, 4, 5)
};

foreach (Shape s in shapes)
{
    Console.WriteLine($"{s.GetType().Name}: area={s.Area():F2}, perimeter={s.Perimeter():F2}");
}

// Output:
// Circle: area=78.54, perimeter=31.42
// Rectangle: area=24.00, perimeter=20.00
// Triangle: area=6.00, perimeter=12.00

abstract class Shape
{
    public string Color { get; set; } = "White";

    public abstract double Area();
    public abstract double Perimeter();
    public virtual string Describe() => $"{GetType().Name} (color: {Color})";
}

class Circle : Shape
{
    private double _radius;
    public Circle(double radius) { _radius = radius; }
    public override double Area() => Math.PI * _radius * _radius;
    public override double Perimeter() => 2 * Math.PI * _radius;
}

class Rectangle : Shape
{
    private double _w, _h;
    public Rectangle(double w, double h) { _w = w; _h = h; }
    public override double Area() => _w * _h;
    public override double Perimeter() => 2 * (_w + _h);
}

class Triangle : Shape
{
    private double _a, _b, _c;
    public Triangle(double a, double b, double c) { _a = a; _b = b; _c = c; }
    public override double Area()
    {
        double s = (_a + _b + _c) / 2;
        return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));  // Heron's formula
    }
    public override double Perimeter() => _a + _b + _c;
}


// ── EXAMPLE 3 — Interfaces ───────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Interfaces ===");

var items = new IExportable[]
{
    new CsvExporter("users"),
    new JsonExporter("products"),
    new XmlExporter("orders")
};

foreach (var item in items)
{
    Console.WriteLine(item.Export());
}

interface IExportable
{
    string Format { get; }
    string Export();
}

class CsvExporter : IExportable
{
    private string _entity;
    public CsvExporter(string entity) { _entity = entity; }
    public string Format => "CSV";
    public string Export() => $"Exporting {_entity}.csv with {Format} format";
}

class JsonExporter : IExportable
{
    private string _entity;
    public JsonExporter(string entity) { _entity = entity; }
    public string Format => "JSON";
    public string Export() => $"Exporting {_entity}.json with {Format} format";
}

class XmlExporter : IExportable
{
    private string _entity;
    public XmlExporter(string entity) { _entity = entity; }
    public string Format => "XML";
    public string Export() => $"Exporting {_entity}.xml with {Format} format";
}


// ── EXAMPLE 4 — Static Members ───────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Static Members ===");

var e1 = new Employee("Alice", "Engineering");
var e2 = new Employee("Bob", "Marketing");
var e3 = new Employee("Carol", "Engineering");

Console.WriteLine($"Total employees: {Employee.TotalCount}");    // 3
Console.WriteLine($"Engineering: {Employee.GetDeptCount("Engineering")}"); // 2

Employee.CompanyName = "Acme Corp";
Console.WriteLine($"Company: {Employee.CompanyName}");

static class IdGenerator
{
    private static int _next = 100;
    public static int Next() => _next++;
}

class Employee
{
    private static int _totalCount = 0;
    private static Dictionary<string, int> _deptCounts = new();

    public static string CompanyName { get; set; } = "Unknown";
    public static int TotalCount => _totalCount;
    public static int GetDeptCount(string dept)
        => _deptCounts.TryGetValue(dept, out int c) ? c : 0;

    public int Id { get; }
    public string Name { get; }
    public string Department { get; }

    public Employee(string name, string department)
    {
        Id = IdGenerator.Next();
        Name = name;
        Department = department;
        _totalCount++;
        _deptCounts[department] = GetDeptCount(department) + 1;
    }

    public override string ToString() => $"[{Id}] {Name} ({Department})";
}


// ── EXAMPLE 5 — Real MVC-like Models ─────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: MVC-Style Models ===");

var task1 = new TaskItem(1, "Build API endpoint") { Priority = Priority.High };
var task2 = new TaskItem(2, "Write unit tests") { DueDate = DateTime.Today.AddDays(3) };
var task3 = new TaskItem(3, "Deploy to staging") { IsCompleted = true };

TaskItem[] tasks = { task1, task2, task3 };

Console.WriteLine("All Tasks:");
foreach (var t in tasks)
    Console.WriteLine($"  {t}");

Console.WriteLine($"\nPending: {Array.FindAll(tasks, t => !t.IsCompleted).Length}");

enum Priority { Low, Medium, High, Critical }

class TaskItem
{
    public int Id { get; }
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? DueDate { get; set; }
    public string? AssignedTo { get; set; }

    private static int _idCounter = 0;

    public TaskItem(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public string Status => IsCompleted ? "Done" : DueDate < DateTime.Today ? "Overdue" : "Pending";

    public override string ToString()
        => $"[{Id}] {Title} | {Priority} | {Status} | Due: {DueDate?.ToString("MMM dd") ?? "No deadline"}";
}

Console.WriteLine("\n✓ Day 02 complete!");
