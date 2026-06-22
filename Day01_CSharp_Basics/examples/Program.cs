// Day 01 — C# Basics: Complete Runnable Examples
// Run: dotnet new console -n Day01 --force && cd Day01
//       (copy this file as Program.cs) && dotnet run

// ── EXAMPLE 1 — Data Types ──────────────────────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Data Types ===");

int age = 28;
double height = 5.11;
decimal salary = 85_000.50m;   // m suffix = decimal literal
bool isEmployed = true;
char initial = 'G';
string name = "Garvit";

Console.WriteLine($"Name: {name}, Age: {age}, Height: {height}");
Console.WriteLine($"Salary: {salary:C}");    // :C = currency format
Console.WriteLine($"Employed: {isEmployed}, Initial: {initial}");
// Output:
// Name: Garvit, Age: 28, Height: 5.11
// Salary: $85,000.50
// Employed: True, Initial: G

// ── EXAMPLE 2 — String Interpolation & Formatting ──────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: String Interpolation ===");

string product = "Laptop";
decimal cost = 1299.99m;
int quantity = 3;

Console.WriteLine($"Product: {product}");
Console.WriteLine($"Unit cost: {cost:F2}");           // 2 decimal places
Console.WriteLine($"Total: {cost * quantity:C}");     // currency format
Console.WriteLine($"In stock: {quantity > 0}");

// Verbatim string (no escape sequences needed)
string path = @"C:\Users\Garvit\Documents\project.txt";
Console.WriteLine($"Path: {path}");

// ── EXAMPLE 3 — if / else / switch ─────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Control Flow ===");

int score = 72;

// Classic if/else
string letterGrade;
if (score >= 90)      letterGrade = "A";
else if (score >= 80) letterGrade = "B";
else if (score >= 70) letterGrade = "C";
else if (score >= 60) letterGrade = "D";
else                  letterGrade = "F";
Console.WriteLine($"Score {score} → Grade: {letterGrade}");  // Grade: C

// Modern switch expression
string result = score switch {
    >= 90 => "Excellent",
    >= 70 => "Good",
    >= 50 => "Needs Improvement",
    _     => "Fail"
};
Console.WriteLine($"Result: {result}");  // Good

// Switch on string
string dayType(string day) => day switch {
    "Saturday" or "Sunday" => "Weekend",
    _ => "Weekday"
};
Console.WriteLine(dayType("Saturday"));  // Weekend
Console.WriteLine(dayType("Monday"));    // Weekday

// ── EXAMPLE 4 — Loops ───────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Loops ===");

// for — countdown
Console.Write("Countdown: ");
for (int i = 5; i >= 1; i--) {
    Console.Write($"{i} ");
}
Console.WriteLine("Go!");

// foreach — iterate array
string[] cities = { "London", "Tokyo", "New York", "Paris" };
Console.WriteLine("\nCities in UPPER:");
foreach (string city in cities) {
    Console.WriteLine($"  {city.ToUpper()}");
}

// while — sum until condition
int total = 0;
int n = 1;
while (n <= 10) {
    total += n;
    n++;
}
Console.WriteLine($"\nSum of 1 to 10 = {total}");  // 55

// Nested loop — multiplication table excerpt
Console.WriteLine("\n3x table (1–5):");
for (int row = 1; row <= 5; row++) {
    Console.WriteLine($"  3 × {row} = {3 * row}");
}

// ── EXAMPLE 5 — Null Handling ───────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Null Handling ===");

string? userInput = null;

// ?? — provide default when null
string displayName = userInput ?? "Guest";
Console.WriteLine($"Welcome, {displayName}!");   // Welcome, Guest!

// ?.  — safe member access
int? inputLength = userInput?.Length;
Console.WriteLine($"Input length: {inputLength ?? -1}"); // -1

// ??= — assign if null
userInput ??= "Anonymous";
Console.WriteLine($"User: {userInput}");         // Anonymous

// Nullable value type
int? optionalId = null;
Console.WriteLine($"Has value: {optionalId.HasValue}"); // False
optionalId = 42;
Console.WriteLine($"Value: {optionalId.Value}");        // 42

// Null check pattern
string? email = null;
if (email is null) {
    Console.WriteLine("No email provided");
}

// ── EXAMPLE 6 — Type Conversion ─────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 6: Type Conversion ===");

// Implicit (safe widening)
int intVal = 100;
long longVal = intVal;      // no cast needed
double doubleVal = intVal;  // no cast needed
Console.WriteLine($"int→long: {longVal}, int→double: {doubleVal}");

// Explicit cast (truncates)
double pi = 3.14159;
int truncatedPi = (int)pi;
Console.WriteLine($"(int)3.14159 = {truncatedPi}");  // 3

// Parse — throws on bad input
try {
    int good = int.Parse("123");
    Console.WriteLine($"Parsed: {good}");

    int bad = int.Parse("abc");  // throws!
} catch (FormatException ex) {
    Console.WriteLine($"Parse failed: {ex.Message}");
}

// TryParse — safe, recommended for user input
string[] inputs = { "42", "3.14", "hello", "-7" };
foreach (string s in inputs) {
    if (int.TryParse(s, out int val)) {
        Console.WriteLine($"'{s}' → {val}");
    } else {
        Console.WriteLine($"'{s}' → not a valid int");
    }
}
// '42' → 42
// '3.14' → not a valid int
// 'hello' → not a valid int
// '-7' → -7

Console.WriteLine("\n✓ Day 01 complete! Move on to exercises/exercise.md");
