// Day 02 — OOP Exercise Solutions

// ── SOLUTION 1 — Vehicle ─────────────────────────────────────────────────────
Console.WriteLine("── Exercise 1: Vehicle ──");

var car = new Vehicle("Toyota", "Camry", 2022);
Console.WriteLine(car);
car.Drive(5);
Console.WriteLine($"After 5km: {car}");
car.Refuel();
Console.WriteLine($"After refuel: {car}");

class Vehicle
{
    public string Make { get; }
    public string Model { get; }
    public int Year { get; }
    private double _fuelLevel;

    public double FuelLevel => _fuelLevel;

    public Vehicle(string make, string model, int year)
    {
        Make = make; Model = model; Year = year;
        _fuelLevel = 1.0;
    }

    public void Drive(double km)
    {
        _fuelLevel = Math.Max(0, _fuelLevel - km * 0.05);
    }

    public void Refuel() => _fuelLevel = 1.0;

    public override string ToString()
        => $"{Make} {Model} ({Year}) — Fuel: {_fuelLevel * 100:F0}%";
}

// ── SOLUTION 2 — Employee Hierarchy ──────────────────────────────────────────
Console.WriteLine("\n── Exercise 2: Employee Hierarchy ──");

Employee[] staff = {
    new Manager("Alice", 80_000m),
    new Developer("Bob", 70_000m, hasCertification: true),
    new Developer("Carol", 65_000m, hasCertification: false)
};

foreach (var e in staff) Console.WriteLine(e.GetPayInfo());

abstract class Employee
{
    public string Name { get; }
    public decimal BaseSalary { get; }

    protected Employee(string name, decimal salary)
    { Name = name; BaseSalary = salary; }

    public abstract decimal CalculateBonus();

    public string GetPayInfo()
    {
        decimal bonus = CalculateBonus();
        return $"{Name}: salary={BaseSalary:C}, bonus={bonus:C}, total={BaseSalary + bonus:C}";
    }
}

class Manager : Employee
{
    public Manager(string name, decimal salary) : base(name, salary) { }
    public override decimal CalculateBonus() => BaseSalary * 0.20m;
    public override string ToString() => $"{Name} (Manager)";
}

class Developer : Employee
{
    public bool HasCertification { get; }
    public Developer(string name, decimal salary, bool hasCertification)
        : base(name, salary) { HasCertification = hasCertification; }
    public override decimal CalculateBonus() => BaseSalary * 0.15m + (HasCertification ? 500m : 0m);
}

// ── SOLUTION 3 — Interfaces ───────────────────────────────────────────────────
Console.WriteLine("\n── Exercise 3: Interfaces ──");

IDescribable[] items = {
    new BookProduct("Design Patterns", "GoF", 45.00m),
    new ElectronicsProduct("AirPods Pro", 249.00m, warrantyYears: 1),
    new FoodProduct("Organic Coffee", 12.99m, "Dec 2025")
};

foreach (var item in items) Console.WriteLine(item.Describe());

Console.WriteLine("\nAfter 10% discount:");
foreach (var item in items)
{
    if (item is IDiscountable disc)
        Console.WriteLine($"{item.GetType().Name.Replace("Product","")}: {disc.ApplyDiscount(10):C}");
}

interface IDescribable { string Describe(); }
interface IDiscountable { decimal ApplyDiscount(int percent); }

class BookProduct : IDescribable, IDiscountable
{
    string _title, _author; decimal _price;
    public BookProduct(string t, string a, decimal p) { _title = t; _author = a; _price = p; }
    public string Describe() => $"Book: '{_title}' by {_author} — {_price:C}";
    public decimal ApplyDiscount(int pct) => _price * (1 - pct / 100m);
}

class ElectronicsProduct : IDescribable, IDiscountable
{
    string _name; decimal _price; int _warranty;
    public ElectronicsProduct(string n, decimal p, int warrantyYears) { _name = n; _price = p; _warranty = warrantyYears; }
    public string Describe() => $"Electronics: '{_name}' — {_price:C} [Warranty: {_warranty}yr]";
    public decimal ApplyDiscount(int pct) => _price * (1 - pct / 100m);
}

class FoodProduct : IDescribable, IDiscountable
{
    string _name, _expiry; decimal _price;
    public FoodProduct(string n, decimal p, string exp) { _name = n; _price = p; _expiry = exp; }
    public string Describe() => $"Food: '{_name}' — {_price:C} [Expires: {_expiry}]";
    public decimal ApplyDiscount(int pct) => _price * (1 - pct / 100m);
}

// ── SOLUTION 4 — Singleton Logger ─────────────────────────────────────────────
Console.WriteLine("\n── Exercise 4: Singleton Logger ──");

Logger.Instance.Log("App started");
Logger.Instance.Log("User logged in: Alice");
Logger.Instance.Log("Task created: Buy groceries");
Logger.Instance.PrintAll();
Console.WriteLine($"Total log entries: {Logger.Count}");

class Logger
{
    private static readonly Logger _instance = new Logger();
    public static Logger Instance => _instance;

    private readonly List<string> _logs = new();
    public static int Count => _instance._logs.Count;

    private Logger() { }

    public void Log(string message)
    {
        _logs.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    public void PrintAll()
    {
        foreach (var log in _logs) Console.WriteLine(log);
    }
}

// ── SOLUTION 5 — Mini Bank System ─────────────────────────────────────────────
Console.WriteLine("\n── Exercise 5: Mini Bank System ──");

var savings = Bank.OpenAccount("Savings");
var checking = Bank.OpenAccount("Checking");

savings.Deposit(1000m);
checking.Deposit(500m);
checking.Withdraw(50m);  // deducts $50 + $1.50 fee

if (savings is SavingsAccount sa) sa.AddMonthlyInterest();

Console.WriteLine("\n=== Bank Summary ===");
Console.WriteLine($"{savings.AccountNumber} (Savings):  Balance {savings.Balance:C}");
Console.WriteLine($"{checking.AccountNumber} (Checking): Balance {checking.Balance:C}");
Console.WriteLine($"Total bank deposits: {Bank.TotalDeposits:C}");

interface IBankAccount
{
    string AccountNumber { get; }
    decimal Balance { get; }
    void Deposit(decimal amount);
    void Withdraw(decimal amount);
}

class SavingsAccount : IBankAccount
{
    public string AccountNumber { get; }
    public decimal Balance { get; private set; }

    public SavingsAccount(string number) { AccountNumber = number; }

    public void Deposit(decimal amount) { Balance += amount; }
    public void Withdraw(decimal amount) { Balance = Math.Max(0, Balance - amount); }
    public void AddMonthlyInterest() { Balance += Balance * 0.02m; }
}

class CheckingAccount : IBankAccount
{
    public string AccountNumber { get; }
    public decimal Balance { get; private set; }

    public CheckingAccount(string number) { AccountNumber = number; }

    public void Deposit(decimal amount) { Balance += amount; }
    public void Withdraw(decimal amount) { Balance = Math.Max(0, Balance - amount - 1.50m); }
}

static class Bank
{
    private static List<IBankAccount> _accounts = new();
    private static int _savingsCount = 0;
    private static int _checkingCount = 0;

    public static decimal TotalDeposits => _accounts.Sum(a => a.Balance);

    public static IBankAccount OpenAccount(string type)
    {
        IBankAccount account = type == "Savings"
            ? new SavingsAccount($"SAV-{++_savingsCount:D3}")
            : new CheckingAccount($"CHK-{++_checkingCount:D3}");
        _accounts.Add(account);
        return account;
    }
}

Console.WriteLine("\n✓ All Day 02 exercises complete!");
