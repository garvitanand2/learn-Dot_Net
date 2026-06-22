# Day 01 — C# Basics

**Time estimate:** 60–75 minutes  
**Daily goal:** Understand C# syntax fundamentals so you can read and write simple programs confidently.

---

## Why C# First?

Before building web apps, you need the language. Think of C# as the grammar rules before writing an essay. ASP.NET MVC is the essay structure — you need both. Today covers the building blocks you'll use *every single day* for the next 14 days.

---

## 1. Variables and Data Types

A variable is a named box that holds a value. C# is *statically typed* — you tell the compiler what kind of value goes in the box.

```csharp
// Integer — whole numbers
int age = 25;
long population = 8_000_000_000L;  // L suffix for long; _ improves readability

// Floating point — numbers with decimals
double score = 98.6;        // 64-bit, general purpose
float temperature = 36.5f;  // 32-bit, f suffix required
decimal price = 9.99m;      // 128-bit, m suffix — use for money (precise)

// Boolean — true/false only
bool isLoggedIn = false;
bool hasPermission = true;

// Character — exactly one character, single quotes
char grade = 'A';
char newline = '\n';  // escape sequences work

// String — zero or more characters, double quotes
string firstName = "Alice";
string empty = "";
string multiLine = @"Line one
Line two";  // verbatim string — @ prefix, no escape needed
```

> **Analogy:** Types are like different shaped boxes. An `int` box only holds whole numbers. A `decimal` box only holds precise decimals. Trying to put the wrong shape value in will fail at *compile time* — before your code even runs, which is much better than failing at runtime.

---

## 2. String Interpolation

Instead of concatenation (`"Hello " + name`), use `$""`:

```csharp
string name = "Alice";
int age = 25;
double gpa = 3.87;

// Interpolated string — prefix with $
string greeting = $"Hello, {name}! You are {age} years old.";
Console.WriteLine(greeting);
// Output: Hello, Alice! You are 25 years old.

// Expressions inside {}
Console.WriteLine($"Next year you'll be {age + 1}.");
Console.WriteLine($"GPA: {gpa:F1}");  // :F1 = format to 1 decimal place
// Output: GPA: 3.9
```

---

## 3. if / else / switch

```csharp
int score = 75;

// Classic if/else
if (score >= 90) {
    Console.WriteLine("A");
} else if (score >= 80) {
    Console.WriteLine("B");
} else if (score >= 70) {
    Console.WriteLine("C");
} else {
    Console.WriteLine("F");
}

// Switch expression (C# 8+ modern style)
string grade = score switch {
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    _     => "F"   // _ is the default case
};
Console.WriteLine(grade);  // C

// Classic switch (still valid)
string day = "Monday";
switch (day) {
    case "Saturday":
    case "Sunday":
        Console.WriteLine("Weekend!");
        break;
    default:
        Console.WriteLine("Weekday");
        break;
}
```

---

## 4. Loops

```csharp
// for loop — when you know how many iterations
for (int i = 0; i < 5; i++) {
    Console.WriteLine($"Iteration {i}");
}

// while loop — when iterations depend on a condition
int count = 0;
while (count < 3) {
    Console.WriteLine($"Count: {count}");
    count++;
}

// foreach loop — iterate over a collection (most common in C#)
string[] fruits = { "apple", "banana", "cherry" };
foreach (string fruit in fruits) {
    Console.WriteLine(fruit.ToUpper());
}

// do-while — executes at least once
int attempt = 0;
do {
    Console.WriteLine($"Attempt {attempt + 1}");
    attempt++;
} while (attempt < 2);
```

---

## 5. Null Handling

Null is the absence of a value. C# has several tools to handle it safely.

```csharp
// Nullable value types — add ? to make a value type nullable
int? optionalAge = null;
double? optionalScore = 95.5;

// Null coalescing operator ?? — "use right side if left is null"
int age = optionalAge ?? 0;     // age = 0 (because optionalAge is null)
Console.WriteLine(age);         // 0

// Null coalescing assignment ??= — assign only if null
optionalAge ??= 18;
Console.WriteLine(optionalAge); // 18

// Nullable reference types (C# 8+)
string? nullableName = null;

// Null-conditional operator ?. — "call method only if not null"
int? length = nullableName?.Length;  // length = null (safe, no NullReferenceException)
Console.WriteLine(length ?? -1);     // -1

// Null forgiving operator ! — tells compiler "I know this isn't null"
string definitelyNotNull = nullableName!;  // use sparingly, can cause runtime crash

// Checking for null
if (nullableName is null) Console.WriteLine("Name is null");
if (nullableName is not null) Console.WriteLine("Name has value");
```

> **Why does this matter?** The dreaded `NullReferenceException` ("Object reference not set to an instance of an object") is the #1 runtime error in .NET apps. These tools help you handle nulls gracefully in your MVC controllers and models.

---

## 6. Type Conversion

```csharp
// Implicit conversion — safe, no data loss
int small = 42;
long big = small;       // int → long is always safe
double d = small;       // int → double is safe

// Explicit cast — may lose data
double pi = 3.14159;
int truncated = (int)pi;    // = 3, decimal part is dropped!
Console.WriteLine(truncated);

// String → int (throws FormatException if string isn't a valid number)
int parsed = int.Parse("42");
Console.WriteLine(parsed);

// Safe string → int (recommended)
string input = "abc";
if (int.TryParse(input, out int result)) {
    Console.WriteLine($"Parsed: {result}");
} else {
    Console.WriteLine("Not a valid number");  // This runs
}

// Any → string
string s = 42.ToString();          // "42"
string s2 = 3.14.ToString("F2");   // "3.14"
string s3 = true.ToString();       // "True"

// Convert class (alternative to Parse)
int fromConvert = Convert.ToInt32("99");
```

---

## Key Takeaways

- C# uses static typing — declare the type when you declare the variable
- Use `decimal` for money, `double` for general math
- `$"..."` string interpolation is cleaner than concatenation
- `switch` expressions (C# 8+) are concise for multi-branch logic
- Prefer `?.` and `??` over explicit null checks — they're idiomatic C#
- Always use `TryParse` over `Parse` for user input
- These concepts appear in *every* controller, model, and view you'll write

---

**Tomorrow Preview:** Day 02 introduces Classes and OOP — how to group related data and behavior into reusable blueprints, which is the foundation for MVC Models.
