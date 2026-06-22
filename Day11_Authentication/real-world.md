# Day 11 — Real-World Context: Authentication in Production

## JWT vs Cookie Authentication

ASP.NET Core Identity (what you learned today) uses **cookie-based** authentication — the server sets a cookie, browser sends it with every request. This is ideal for web apps that render HTML.

For APIs consumed by mobile apps or SPAs, **JWT (JSON Web Tokens)** is used:

```csharp
// API — JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new() {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = "https://myapp.com",
            ValidAudience = "https://myapp.com",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });
```

The Day 13 Web API can use JWT. The MVC app uses cookies. Both can coexist.

---

## Claims-Based Authorization for Fine-Grained Control

```csharp
// Adding custom claims at login
public async Task<IActionResult> Login(LoginViewModel vm)
{
    var user = await _userManager.FindByEmailAsync(vm.Email);
    // ...
    var claims = new List<Claim>
    {
        new Claim("Department", user.Department ?? ""),
        new Claim("SubscriptionTier", user.SubscriptionTier ?? "Free"),
    };
    await _userManager.AddClaimsAsync(user, claims);
    // OR add to the sign-in cookie directly:
    await _signInManager.SignInWithClaimsAsync(user, vm.RememberMe, claims);
}

// Policy using claims
builder.Services.AddAuthorization(opt => {
    opt.AddPolicy("PremiumUser", policy =>
        policy.RequireClaim("SubscriptionTier", "Pro", "Enterprise"));
    opt.AddPolicy("EngineeringTeam", policy =>
        policy.RequireClaim("Department", "Engineering"));
});

// Use policy on controller
[Authorize(Policy = "PremiumUser")]
public IActionResult ExportData() => View();
```

---

## Two-Factor Authentication

Identity has built-in 2FA support:

```csharp
// After successful password login, check if 2FA is required
var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);
if (result.RequiresTwoFactor)
{
    // Redirect to 2FA verification page
    return RedirectToAction("TwoFactorLogin");
}

// In TwoFactorLogin POST
var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(code, rememberMe, rememberMachine: false);
```

---

## Security Best Practices

1. **Never store passwords in plaintext** — Identity handles hashing with PBKDF2 (100,000 iterations)
2. **Use HTTPS always** — cookies with `Secure` flag are only sent over HTTPS
3. **Set appropriate cookie expiry** — 14-day sliding expiry is standard for "Remember Me"
4. **Rate-limit login attempts** — `lockoutOnFailure: true` does this automatically
5. **Validate email addresses** — `options.SignIn.RequireConfirmedAccount = true` prevents fake accounts
6. **Use `LocalRedirect()`** — prevents open redirect attacks after login
7. **Scope data to user** — always filter by UserId, never trust client-provided user IDs

---

## Connecting to Future Days

- **Day 13:** The Web API uses `[Authorize]` too, but returns `401 Unauthorized` JSON instead of redirecting to login. Bearer token authentication replaces cookies for API clients.
- **Day 14:** `UserManager<T>` and `SignInManager<T>` are injected via DI — exactly the same pattern you'll use for your own services in Day 14.
- **Day 15:** The capstone uses Identity for register/login, `[Authorize]` on the tasks controller, and scopes all task queries to the current user.
