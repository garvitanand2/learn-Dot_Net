// Day 11 — Authentication: Console Simulation of Identity Flow
// Real Identity requires an MVC project. This demonstrates the concepts.

// ── EXAMPLE 1 — Password Hashing Simulation ───────────────────────────────────
Console.WriteLine("=== EXAMPLE 1: Password Hashing (Identity does this automatically) ===\n");

string SimulateHash(string password)
{
    using var sha = System.Security.Cryptography.SHA256.Create();
    var bytes = System.Text.Encoding.UTF8.GetBytes(password + "salt-per-user");
    return "hashed_" + Convert.ToBase64String(sha.ComputeHash(bytes))[..20];
}

bool VerifyPassword(string inputPassword, string storedHash) =>
    SimulateHash(inputPassword) == storedHash;

string hash = SimulateHash("SecureP@ss123");
Console.WriteLine($"Password 'SecureP@ss123' stored as: {hash}");
Console.WriteLine($"Verify 'SecureP@ss123': {VerifyPassword("SecureP@ss123", hash)}");
Console.WriteLine($"Verify 'wrongpassword': {VerifyPassword("wrongpassword", hash)}");
Console.WriteLine("\n(Identity uses PBKDF2 with salting, much stronger than SHA256)");

// ── EXAMPLE 2 — Register Flow ─────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 2: Registration Flow ===");

var userStore = new FakeUserStore();
var authService = new FakeAuthService(userStore);

Console.WriteLine("\nRegistering Alice:");
var reg1 = await authService.RegisterAsync("Alice Johnson", "alice@company.com", "SecureP@ss123");
Console.WriteLine($"  Result: {reg1}");

Console.WriteLine("\nRegistering with same email (should fail):");
var reg2 = await authService.RegisterAsync("Alice Copy", "alice@company.com", "AnotherPass123");
Console.WriteLine($"  Result: {reg2}");

Console.WriteLine("\nRegistering with weak password:");
var reg3 = await authService.RegisterAsync("Bob", "bob@company.com", "short");
Console.WriteLine($"  Result: {reg3}");

// ── EXAMPLE 3 — Login Flow ────────────────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 3: Login Flow ===");

Console.WriteLine("\nLogin with correct credentials:");
var login1 = await authService.LoginAsync("alice@company.com", "SecureP@ss123");
Console.WriteLine($"  Result: {login1.Message}");
if (login1.Success) Console.WriteLine($"  Session: user={login1.User?.Name}, userId={login1.User?.Id}");

Console.WriteLine("\nLogin with wrong password:");
var login2 = await authService.LoginAsync("alice@company.com", "wrongpassword");
Console.WriteLine($"  Result: {login2.Message}");

Console.WriteLine("\nLogin with non-existent user:");
var login3 = await authService.LoginAsync("nobody@company.com", "pass123");
Console.WriteLine($"  Result: {login3.Message}");

// Simulate lockout after 5 failed attempts
Console.WriteLine("\nSimulating brute-force (5 failed attempts):");
for (int i = 1; i <= 6; i++)
{
    var result = await authService.LoginAsync("alice@company.com", "wrongwrong");
    Console.WriteLine($"  Attempt {i}: {result.Message}");
}

// ── EXAMPLE 4 — Authorization Checks ─────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 4: Authorization ===");

var alice = new FakeUser { Id = "u1", Name = "Alice", Email = "alice@company.com", Roles = new[] { "User" } };
var admin = new FakeUser { Id = "u2", Name = "Bob",   Email = "bob@company.com",   Roles = new[] { "Admin", "User" } };
var anon  = (FakeUser?)null;

void CheckAccess(FakeUser? user, string resource, string[] allowedRoles)
{
    bool isAuthenticated = user != null;
    bool isAuthorized    = user != null && user.Roles.Any(r => allowedRoles.Contains(r) || allowedRoles.Contains("*"));

    string who   = user?.Name ?? "Anonymous";
    string result = !isAuthenticated ? "→ Redirect to Login (401)"
                  : !isAuthorized   ? "→ Access Denied (403)"
                  : "→ Access Granted ✓";

    Console.WriteLine($"  {who,-10} accessing [{resource}] (roles: [{string.Join(",", allowedRoles)}]): {result}");
}

CheckAccess(alice, "Tasks Index",   new[] { "*" });           // any logged-in user
CheckAccess(anon,  "Tasks Index",   new[] { "*" });           // anonymous — redirect
CheckAccess(alice, "Admin Panel",   new[] { "Admin" });       // user — denied
CheckAccess(admin, "Admin Panel",   new[] { "Admin" });       // admin — granted
CheckAccess(alice, "Delete Task",   new[] { "Admin", "User" }); // user — granted

// ── EXAMPLE 5 — Claims and User Info ──────────────────────────────────────────
Console.WriteLine("\n=== EXAMPLE 5: Claims-Based Identity ===");

var claims = new Dictionary<string, string>
{
    ["NameIdentifier"] = "user-id-abc123",
    ["Name"]           = "alice@company.com",
    ["Email"]          = "alice@company.com",
    ["Role"]           = "User",
    ["FullName"]       = "Alice Johnson",
    ["Department"]     = "Engineering",
};

Console.WriteLine("Claims in the authenticated user's cookie:");
foreach (var (type, value) in claims)
    Console.WriteLine($"  {type,-20}: {value}");

Console.WriteLine("\nReading in controller (simulated):");
Console.WriteLine($"  User.FindFirstValue(NameIdentifier): {claims["NameIdentifier"]}");
Console.WriteLine($"  User.Identity.Name:                  {claims["Name"]}");
Console.WriteLine($"  User.IsInRole(\"Admin\"):               {claims.ContainsKey("Role") && claims["Role"] == "Admin"}");

Console.WriteLine("\n✓ Day 11 complete!");
Console.WriteLine("In a real MVC project, see notes.md for full Identity setup steps.");

// ── Fake Identity Classes ──────────────────────────────────────────────────────
class FakeUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string[] Roles { get; set; } = Array.Empty<string>();
    public int FailedLoginAttempts { get; set; }
    public bool IsLockedOut { get; set; }
}

class FakeUserStore
{
    private List<FakeUser> _users = new();
    public FakeUser? FindByEmail(string email) => _users.FirstOrDefault(u => u.Email == email);
    public void Add(FakeUser user) => _users.Add(user);
}

class LoginResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public FakeUser? User { get; set; }
}

class FakeAuthService
{
    private readonly FakeUserStore _store;
    private const int MaxAttempts = 5;

    public FakeAuthService(FakeUserStore store) => _store = store;

    static string Hash(string pwd) => "hashed_" + pwd.GetHashCode().ToString("X");
    static bool Verify(string pwd, string hash) => Hash(pwd) == hash;

    public async Task<string> RegisterAsync(string name, string email, string password)
    {
        await Task.CompletedTask;
        if (_store.FindByEmail(email) != null) return "Failed: Email already registered";
        if (password.Length < 8) return "Failed: Password must be at least 8 characters";
        _store.Add(new FakeUser { Name = name, Email = email, PasswordHash = Hash(password), Roles = new[] { "User" } });
        return "Success: User registered and logged in";
    }

    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        await Task.CompletedTask;
        var user = _store.FindByEmail(email);
        if (user == null) return new LoginResult { Message = "Failed: Invalid email or password" };
        if (user.IsLockedOut) return new LoginResult { Message = "Failed: Account is locked out" };
        if (!Verify(password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxAttempts) user.IsLockedOut = true;
            return new LoginResult { Message = $"Failed: Invalid password ({user.FailedLoginAttempts}/{MaxAttempts} attempts)" };
        }
        user.FailedLoginAttempts = 0;
        return new LoginResult { Success = true, Message = "Success: Logged in", User = user };
    }
}
