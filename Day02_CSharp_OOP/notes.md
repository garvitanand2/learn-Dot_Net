# Day 02 — C# Object-Oriented Programming

**Time estimate:** 60–75 minutes  
**Daily goal:** Design classes with properties, constructors, and inheritance. Understand interfaces and why they matter for MVC.

---

## Why OOP?

OOP is how you organize code at scale. A variable holds one value. A class holds many related values *and* the behavior that operates on them. In MVC: Models are classes. Controllers are classes. Every EF Core entity is a class. You cannot escape OOP — so today you learn to love it.

> **Analogy:** A class is a blueprint for a house. An object is the actual house built from that blueprint. You can build many houses from one blueprint, each with different paint color (data) but same structure (code).

---

## 1. Classes and Objects

```csharp
// Class definition — a blueprint
public class Product
{
    // Fields — raw storage (typically private)
    private string _name;
    private decimal _price;

    // Constructor — runs when you do "new Product(...)"
    public Product(string name, decimal price)
    {
        _name = name;
        _price = price;
    }

    // Method — behavior associated with the class
    public string GetSummary()
    {
        return $"{_name} costs {_price:C}";
    }
}

// Creating objects from the blueprint
Product laptop = new Product("Laptop Pro", 1299.99m);
Product phone = new Product("Galaxy S24", 799.00m);

Console.WriteLine(laptop.GetSummary());  // Laptop Pro costs $1,299.99
Console.WriteLine(phone.GetSummary());   // Galaxy S24 costs $799.00
```

---

## 2. Properties

Properties are the idiomatic C# way to expose class data. They look like fields but have `get`/`set` accessors.

```csharp
public class Product
{
    // Auto-property — compiler generates the backing field automatically
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Read-only auto-property
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    // Init-only — can be set at construction only (C# 9+)
    public string Sku { get; init; } = "";

    // Full property with custom logic
    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative");
            _price = value;
        }
    }

    // Computed property — no backing field, calculated on the fly
    public bool IsExpensive => _price > 500;
    public string DisplayPrice => $"{_price:C}";
}

// Object initializer — set multiple properties at once
var product = new Product
{
    Id = 1,
    Name = "Wireless Mouse",
    Price = 29.99m,
    Sku = "WM-001"
};

Console.WriteLine(product.IsExpensive);   // False
Console.WriteLine(product.DisplayPrice);  // $29.99
```

---

## 3. Access Modifiers

| Modifier | Accessible from... |
|----------|-------------------|
| `public` | Anywhere |
| `private` | Only within this class |
| `protected` | This class and derived classes |
| `internal` | Same assembly/project |
| `protected internal` | Same assembly OR derived classes |

```csharp
public class BankAccount
{
    public string Owner { get; }              // public — anyone can read
    private decimal _balance;                 // private — only this class
    protected string AccountType = "Savings"; // subclasses can access

    public BankAccount(string owner, decimal initialDeposit)
    {
        Owner = owner;
        _balance = initialDeposit;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Invalid amount");
        _balance += amount;
    }

    public decimal GetBalance() => _balance;   // controlled access
}
```

---

## 4. Inheritance

Inheritance lets a child class reuse and extend a parent class.

```csharp
// Base class
public class Animal
{
    public string Name { get; set; } = "";

    public Animal(string name) { Name = name; }

    // virtual — subclasses can override this
    public virtual string Speak() => "...";

    // non-virtual — cannot be overridden
    public string GetInfo() => $"Animal: {Name}";
}

// Derived class
public class Dog : Animal
{
    public string Breed { get; set; } = "";

    public Dog(string name, string breed) : base(name)  // calls Animal's constructor
    {
        Breed = breed;
    }

    // override — replaces the base implementation
    public override string Speak() => "Woof!";

    public string GetFullInfo() => $"{GetInfo()}, Breed: {Breed}";
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override string Speak() => "Meow!";
}

// Polymorphism — treat different types uniformly via base type
Animal[] animals = { new Dog("Rex", "Labrador"), new Cat("Whiskers") };
foreach (Animal a in animals)
{
    Console.WriteLine($"{a.Name} says {a.Speak()}");
}
// Rex says Woof!
// Whiskers says Meow!
```

---

## 5. Interfaces

An interface is a contract — a list of methods/properties that a class *promises* to implement. Unlike inheritance (one parent), a class can implement many interfaces.

```csharp
// Interface — defines the contract, no implementation
public interface IShippable
{
    double WeightKg { get; }
    string ShipTo { get; }
    decimal CalculateShippingCost();
}

public interface IDiscountable
{
    decimal ApplyDiscount(decimal percentage);
}

// Class implementing multiple interfaces
public class PhysicalProduct : Product, IShippable, IDiscountable
{
    public double WeightKg { get; set; }
    public string ShipTo { get; set; } = "";

    public decimal CalculateShippingCost()
    {
        return WeightKg switch
        {
            <= 0.5  => 3.99m,
            <= 2.0  => 6.99m,
            <= 10.0 => 12.99m,
            _       => 19.99m
        };
    }

    public decimal ApplyDiscount(decimal percentage)
        => Price * (1 - percentage / 100);
}

// Code that works with ANY IShippable — doesn't care about the concrete type
static void PrintShipping(IShippable item)
{
    Console.WriteLine($"Shipping to {item.ShipTo}: {item.CalculateShippingCost():C}");
}
```

---

## 6. Static Classes and Members

```csharp
// Static class — cannot be instantiated, only has static members
public static class MathHelper
{
    public const double Pi = 3.14159265359;    // const is implicitly static

    public static double CircleArea(double radius) => Pi * radius * radius;
    public static double Hypotenuse(double a, double b) => Math.Sqrt(a * a + b * b);
}

// Call directly on the class — no 'new' needed
Console.WriteLine(MathHelper.CircleArea(5));  // 78.54

// Static member on a non-static class
public class ProductCatalog
{
    private static int _totalCreated = 0;  // shared across all instances

    public int Id { get; }
    public static int TotalCreated => _totalCreated;

    public ProductCatalog() { Id = ++_totalCreated; }
}

var p1 = new ProductCatalog(); // Id = 1
var p2 = new ProductCatalog(); // Id = 2
Console.WriteLine(ProductCatalog.TotalCreated); // 2
```

---

## Key Takeaways

- A class is a blueprint; an object is an instance of that blueprint
- Use auto-properties (`{ get; set; }`) for simple data, full properties when you need validation logic
- `public` for what consumers need; `private` for internal implementation
- Inheritance (`:`): "is-a" relationship — Dog IS an Animal
- Interface: a contract that any class can fulfill — enables polymorphism without forcing a hierarchy
- `static` members belong to the class, not an instance
- `virtual`/`override` enables runtime polymorphism

---

**Tomorrow Preview:** Day 03 covers Lists, LINQ, and Generics — the tools you'll use to query collections of objects (like "find all tasks due this week") which is the core of almost every MVC action method.
