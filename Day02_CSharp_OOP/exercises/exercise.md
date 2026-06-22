# Day 02 Exercises — C# OOP

---

## Exercise 1 — Vehicle Class

**Task:** Create a `Vehicle` class with:
- Properties: `Make` (string), `Model` (string), `Year` (int), `FuelLevel` (double, 0.0–1.0)
- Constructor that sets Make, Model, Year with full tank (1.0)
- Method `Drive(double km)`: reduces FuelLevel by 0.05 per km, cannot go below 0
- Method `Refuel()`: sets FuelLevel back to 1.0
- Override `ToString()` to show all info

**Expected output:**
```
Toyota Camry (2022) — Fuel: 100%
After 5km: Toyota Camry (2022) — Fuel: 75%
After refuel: Toyota Camry (2022) — Fuel: 100%
```

**Hint:** Store FuelLevel as double (0.0–1.0). Display as percentage: `(FuelLevel * 100):F0`.

---

## Exercise 2 — Employee Hierarchy

**Task:**  
Create a base class `Employee` with `Name`, `BaseSalary`, and abstract method `CalculateBonus()`.  
Create two derived classes:
- `Manager`: bonus is 20% of base salary
- `Developer`: bonus is 15% of base salary + $500 if they have a certification (`HasCertification` bool)

**Expected output:**
```
Alice (Manager): salary=$80,000.00, bonus=$16,000.00, total=$96,000.00
Bob (Developer, certified): salary=$70,000.00, bonus=$11,000.00, total=$81,000.00
Carol (Developer): salary=$65,000.00, bonus=$9,750.00, total=$74,750.00
```

**Hint:** Declare `CalculateBonus()` as `abstract decimal` in base class. Use `override` in derived classes.

---

## Exercise 3 — Interface: IComparable Pattern

**Task:** Create a `Product` class implementing two interfaces:
- `IDescribable`: `string Describe()` method
- `IDiscountable`: `decimal ApplyDiscount(int percent)` method

Create 3 different product instances. Store them as `IDescribable[]` and call `Describe()` on each. Then cast to `IDiscountable` and apply a 10% discount.

**Expected output:**
```
Book: 'Design Patterns' by GoF — $45.00
Electronics: 'AirPods Pro' — $249.00 [Warranty: 1yr]
Food: 'Organic Coffee' — $12.99 [Expires: Dec 2025]

After 10% discount:
Book: $40.50
Electronics: $224.10
Food: $11.69
```

**Hint:** Each product type is a different class implementing both interfaces. Use the `is` keyword or cast with `(IDiscountable)`.

---

## Exercise 4 — Static Counter with Singleton

**Task:** Create a `Logger` class that:
- Is a **singleton** (only one instance can exist — use a static property)
- Keeps a `List<string>` of log messages
- Has `Log(string message)` method that adds timestamp + message
- Has `PrintAll()` that prints all logs
- Has static `Count` property

**Expected output:**
```
[10:30:01] App started
[10:30:02] User logged in: Alice
[10:30:03] Task created: Buy groceries
Total log entries: 3
```

**Hint:** Private constructor + `public static Logger Instance { get; } = new Logger();`

---

## Exercise 5 — Mini Bank System (Multi-concept)

**Task:** Design a small bank system:
1. `IBankAccount` interface: `Deposit(decimal)`, `Withdraw(decimal)`, `decimal Balance { get; }`, `string AccountNumber { get; }`
2. `SavingsAccount` class: implements `IBankAccount`, has 2% monthly interest, `AddMonthlyInterest()` method
3. `CheckingAccount` class: implements `IBankAccount`, has $1.50 transaction fee on every withdrawal
4. Static `Bank` class: keeps a list of all accounts, `OpenAccount()` method, `TotalDeposits` property

Demonstrate: Open 2 accounts, deposit money, make withdrawals, add interest to savings, print summary.

**Expected output:**
```
=== Bank Summary ===
SAV-001 (Savings):  Balance $1,020.00 (after interest)
CHK-001 (Checking): Balance $448.50   (after $1.50 fee)
Total bank deposits: $1,468.50
```

**Hint:** Generate account numbers statically (e.g. `"SAV-" + counter.ToString("D3")`). The `Withdraw` in CheckingAccount deducts amount + $1.50 fee.
