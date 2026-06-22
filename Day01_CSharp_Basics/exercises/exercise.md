# Day 01 Exercises — C# Basics

Complete these in a new console app (`dotnet new console -n Day01Exercises`).  
Check your answers against `solution/Solution.cs`.

---

## Exercise 1 — Personal Info Card

**Task:** Declare variables for a person's name, age, height (in meters), and email. Print a formatted info card.

**Expected output:**
```
===== Info Card =====
Name   : Alice Johnson
Age    : 32
Height : 1.65 m
Email  : alice@example.com
Adult  : True
=====================
```

**Hint:** Use `$""` string interpolation. Height should be a `double`, age an `int`, name and email `string`.

---

## Exercise 2 — Grade Calculator

**Task:** Ask the user to enter a numeric score (0–100). Print the letter grade AND a descriptive message.

| Score | Grade | Message |
|-------|-------|---------|
| 90–100 | A | Outstanding |
| 80–89 | B | Good job |
| 70–79 | C | Satisfactory |
| 60–69 | D | Needs work |
| 0–59 | F | Please retake |

**Expected output (if user types 85):**
```
Enter score (0-100): 85
Grade: B — Good job
```

**Hint:** Use `Console.ReadLine()` to get input, `int.TryParse()` to convert it safely. Use a `switch` expression for the grade.

---

## Exercise 3 — FizzBuzz with Twist

**Task:** Print numbers from 1 to 30. But:
- If divisible by 3: print "Fizz"
- If divisible by 5: print "Buzz"  
- If divisible by both: print "FizzBuzz"
- Otherwise: print the number

Then print a summary: how many Fizz, Buzz, FizzBuzz, and regular numbers.

**Expected output (partial):**
```
1
2
Fizz
4
Buzz
Fizz
7
...
FizzBuzz
...
---
Fizz count:   10
Buzz count:   4
FizzBuzz:     2
Numbers:      14
```

**Hint:** Use `%` (modulo) operator. Declare counter variables before the loop.

---

## Exercise 4 — Null-Safe User Lookup

**Task:** Create a method `GetUserEmail(string? username)` that:
- Returns `"unknown@example.com"` if username is null
- Returns `$"{username.ToLower()}@company.com"` otherwise

Also demonstrate null-conditional access: show the length of the email or `-1` if null.

**Expected output:**
```
User: alice → alice@company.com (length: 19)
User: null  → unknown@example.com (length: 19)
```

**Hint:** Use the `??` and `?.` operators. Put the method after the top-level statements using a `static` local function or just inline the logic.

---

## Exercise 5 — Shopping Cart (Multi-concept)

**Task:** Build a mini shopping cart:
1. Create an array of 5 item prices: `{ 9.99, 24.50, 4.99, 14.75, 0.99 }`
2. Loop through and display each item with its index (1-based) and price formatted as currency
3. Calculate and display the subtotal, 10% tax, and total
4. If total > $40, print "FREE SHIPPING!" otherwise "Shipping: $5.99"
5. Use `TryParse` to let user override one item price (index 1) via console input

**Expected output:**
```
=== Shopping Cart ===
1. $9.99
2. $24.50
3. $4.99
4. $14.75
5. $0.99

Subtotal : $55.22
Tax (10%): $5.52
Total    : $60.74
FREE SHIPPING!

Override item 1 price (press Enter to skip): 15.00
Updated total: $65.75
```

**Hint:** Use `decimal` for prices (money). Calculate tax as `subtotal * 0.10m`. Use a `for` loop (not `foreach`) to track the index.
