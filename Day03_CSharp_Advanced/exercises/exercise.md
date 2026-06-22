# Day 03 Exercises — Collections, LINQ & Generics

---

## Exercise 1 — Student Grade Analysis

**Task:** Given a list of students with names and scores, use LINQ to:
1. Find students with score >= 80 (honors)
2. Find the highest scorer
3. Calculate class average
4. List students sorted by score descending
5. Group by pass/fail (>= 60 is pass)

```csharp
var students = new List<(string Name, int Score)> {
    ("Alice", 92), ("Bob", 58), ("Carol", 85),
    ("Dave", 73), ("Eve", 96), ("Frank", 61)
};
```

**Expected output:**
```
Honors (>=80): Alice (92), Carol (85), Eve (96)
Top scorer: Eve (96)
Class average: 77.5
Ranked: Eve(96) > Alice(92) > Carol(85) > Dave(73) > Frank(61) > Bob(58)
Pass: 5, Fail: 1
```

**Hint:** Use `.Where()`, `.MaxBy()`, `.Average()`, `.OrderByDescending()`, `.GroupBy()`.

---

## Exercise 2 — Inventory Dictionary

**Task:** Build an inventory system using `Dictionary<string, int>` (product → quantity):
1. Add 5 products with quantities
2. Restock one product (add 50 to existing)
3. Sell some stock (subtract, never go below 0)
4. Find out-of-stock products
5. Print sorted by quantity descending

**Expected output:**
```
=== Inventory ===
Banana    : 130
Apple     : 80
Cherry    : 45
Mango     : 20
Dragonfruit: 0 [OUT OF STOCK]

Out of stock: Dragonfruit
```

**Hint:** `TryGetValue` for safe read; `Math.Max(0, qty - sold)` to prevent negative stock.

---

## Exercise 3 — LINQ Chaining

**Task:** Given the product list below, write a single LINQ chain to produce a formatted report:
- Only in-stock products (stock > 0)
- Only price between $10 and $200
- Sort by category, then price ascending
- Show top 5
- Format: `"[Category] Name — $Price (Qty: stock)"`

```csharp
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
```

**Expected output:**
```
[Books] Novel — $12.00 (Qty: 100)
[Books] Dictionary — $28.00 (Qty: 30)
[Electronics] USB Hub — $25.00 (Qty: 50)
[Electronics] Headphones — $89.00 (Qty: 12)
[Stationery] Pen Set — $15.00 (Qty: 80)
```

**Hint:** Chain: `.Where()` → `.OrderBy().ThenBy()` → `.Take(5)` → `.Select()`.

---

## Exercise 4 — Generic Repository

**Task:** Create a generic `Repository<T>` class that:
- Stores items in a `List<T>`
- Has `Add(T item)`, `Remove(T item)`, `GetAll()`, `Count` property
- Has `Find(Func<T, bool> predicate)` that returns matching items

Test it with both `string` and a `Task` record type.

**Expected output:**
```
String repo: 3 items
Tasks repo: 2 total, 1 completed
Strings containing 'a': hello world, java
```

**Hint:** `Find` method signature: `public IEnumerable<T> Find(Func<T, bool> predicate)`.

---

## Exercise 5 — Sales Report (Multi-concept)

**Task:** Build a complete sales report system:

```csharp
record Sale(string Product, string Category, decimal Amount, DateTime Date, string Region);
```

Generate fake sales data (10–15 records, various categories, regions, dates in last 30 days).

Produce this report using LINQ:
1. **Total sales** by region (Dictionary → sorted by amount desc)
2. **Top 3 products** by total revenue
3. **Daily trend**: total amount per day, last 7 days
4. **Category breakdown**: count, total, average per category
5. **Best day** (highest total sales on a single day)

**Expected output:**
```
=== Sales Report ===

By Region:
  West:  $4,850.00
  East:  $3,200.00
  North: $1,950.00

Top 3 Products:
  1. Laptop Pro:    $3,600.00
  2. Galaxy S24:    $2,100.00
  3. AirPods:       $900.00

Category Breakdown:
  Electronics: 8 sales, $6,700.00 total, $837.50 avg
  Books:        4 sales, $180.00 total,  $45.00 avg

Best Day: Jun 15 — $2,800.00
```

**Hint:** Use `GroupBy` for regions and categories. Use `.Date` property of `DateTime` to group by day. Create 15 `Sale` records manually at the top of the solution.
