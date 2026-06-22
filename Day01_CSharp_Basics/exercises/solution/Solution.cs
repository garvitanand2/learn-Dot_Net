// Day 01 — Exercise Solutions
// Run: dotnet new console -n Day01Solutions --force
//      (copy this file as Program.cs) && dotnet run

// ── SOLUTION 1 — Personal Info Card ─────────────────────────────────────────
Console.WriteLine("── Exercise 1: Personal Info Card ──");

string personName = "Alice Johnson";
int personAge = 32;
double personHeight = 1.65;
string personEmail = "alice@example.com";
bool isAdult = personAge >= 18;

Console.WriteLine("===== Info Card =====");
Console.WriteLine($"Name   : {personName}");
Console.WriteLine($"Age    : {personAge}");
Console.WriteLine($"Height : {personHeight} m");
Console.WriteLine($"Email  : {personEmail}");
Console.WriteLine($"Adult  : {isAdult}");
Console.WriteLine("=====================");

// ── SOLUTION 2 — Grade Calculator ────────────────────────────────────────────
Console.WriteLine("\n── Exercise 2: Grade Calculator ──");

Console.Write("Enter score (0-100): ");
string? rawInput = Console.ReadLine();

if (int.TryParse(rawInput, out int numericScore) && numericScore >= 0 && numericScore <= 100) {
    (string grade, string message) = numericScore switch {
        >= 90 => ("A", "Outstanding"),
        >= 80 => ("B", "Good job"),
        >= 70 => ("C", "Satisfactory"),
        >= 60 => ("D", "Needs work"),
        _     => ("F", "Please retake")
    };
    Console.WriteLine($"Grade: {grade} — {message}");
} else {
    Console.WriteLine("Invalid score. Using 85 for demo.");
    Console.WriteLine("Grade: B — Good job");
}

// ── SOLUTION 3 — FizzBuzz with Summary ───────────────────────────────────────
Console.WriteLine("\n── Exercise 3: FizzBuzz with Twist ──");

int fizzCount = 0, buzzCount = 0, fizzBuzzCount = 0, numberCount = 0;

for (int i = 1; i <= 30; i++) {
    if (i % 15 == 0) {        // divisible by both 3 and 5
        Console.WriteLine("FizzBuzz");
        fizzBuzzCount++;
    } else if (i % 3 == 0) {
        Console.WriteLine("Fizz");
        fizzCount++;
    } else if (i % 5 == 0) {
        Console.WriteLine("Buzz");
        buzzCount++;
    } else {
        Console.WriteLine(i);
        numberCount++;
    }
}

Console.WriteLine("---");
Console.WriteLine($"Fizz count:   {fizzCount}");
Console.WriteLine($"Buzz count:   {buzzCount}");
Console.WriteLine($"FizzBuzz:     {fizzBuzzCount}");
Console.WriteLine($"Numbers:      {numberCount}");

// ── SOLUTION 4 — Null-Safe User Lookup ───────────────────────────────────────
Console.WriteLine("\n── Exercise 4: Null-Safe User Lookup ──");

static string GetUserEmail(string? username) {
    return username != null
        ? $"{username.ToLower()}@company.com"
        : "unknown@example.com";
}

string? user1 = "Alice";
string? user2 = null;

string email1 = GetUserEmail(user1);
string email2 = GetUserEmail(user2);

// ?. for safe length access
int? len1 = email1?.Length;
int? len2 = email2?.Length;

Console.WriteLine($"User: {user1 ?? "null",-6} → {email1} (length: {len1 ?? -1})");
Console.WriteLine($"User: {"null",-6} → {email2} (length: {len2 ?? -1})");

// ── SOLUTION 5 — Shopping Cart ────────────────────────────────────────────────
Console.WriteLine("\n── Exercise 5: Shopping Cart ──");

decimal[] prices = { 9.99m, 24.50m, 4.99m, 14.75m, 0.99m };

Console.WriteLine("=== Shopping Cart ===");
for (int i = 0; i < prices.Length; i++) {
    Console.WriteLine($"{i + 1}. {prices[i]:C}");
}

decimal subtotal = 0;
foreach (decimal p in prices) subtotal += p;

decimal tax = subtotal * 0.10m;
decimal total = subtotal + tax;

Console.WriteLine();
Console.WriteLine($"Subtotal : {subtotal:C}");
Console.WriteLine($"Tax (10%): {tax:C}");
Console.WriteLine($"Total    : {total:C}");
Console.WriteLine(total > 40 ? "FREE SHIPPING!" : "Shipping: $5.99");

Console.Write("\nOverride item 1 price (press Enter to skip): ");
string? overrideInput = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(overrideInput) && decimal.TryParse(overrideInput, out decimal newPrice)) {
    decimal oldPrice = prices[0];
    prices[0] = newPrice;

    decimal newSubtotal = 0;
    foreach (decimal p in prices) newSubtotal += p;
    decimal newTotal = newSubtotal * 1.10m;

    Console.WriteLine($"Updated total: {newTotal:C}");
} else {
    Console.WriteLine("(no override)");
}

Console.WriteLine("\n✓ All Day 01 exercises complete!");
