# Day 15 — Real-World Context: Production .NET MVC Apps

## What Makes This App Production-Ready?

The Task Manager you built in the capstone already implements many production patterns. Here's how it compares to apps running at scale, and what you'd add next.

---

## Deployment to Azure App Service

```bash
# Install Azure CLI and log in
az login

# Create resource group and app service plan
az group create -n taskmanager-rg -l eastus
az appservice plan create -n taskmanager-plan -g taskmanager-rg --sku B1

# Create the web app
az webapp create -n my-task-manager -g taskmanager-rg -p taskmanager-plan --runtime "DOTNET|8.0"

# Set connection string (use Azure SQL, not SQLite in production)
az webapp config connection-string set \
  -n my-task-manager -g taskmanager-rg \
  --settings DefaultConnection="Server=tcp:..." \
  --connection-string-type SQLAzure

# Deploy
dotnet publish -c Release -o ./publish
az webapp deployment source config-zip \
  -n my-task-manager -g taskmanager-rg \
  --src ./publish.zip
```

---

## Production Error Handling

```csharp
// Program.cs — production error handler
app.UseExceptionHandler(errApp => {
    errApp.Run(async ctx => {
        var err = ctx.Features.Get<IExceptionHandlerFeature>();
        var logger = ctx.RequestServices.GetRequiredService<ILogger<Program>>();

        logger.LogError(err?.Error, "Unhandled exception: {Path}", ctx.Request.Path);

        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = 500;
            await ctx.Response.WriteAsJsonAsync(new {
                error = "An unexpected error occurred",
                traceId = Activity.Current?.Id
            });
        }
        else
        {
            ctx.Response.Redirect("/Home/Error");
        }
    });
});
```

---

## Secrets Management

Never store passwords, API keys, or connection strings in code or `appsettings.json`:

```bash
# Development: User Secrets (stored in %APPDATA%/Microsoft/UserSecrets/)
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=local.db"
dotnet user-secrets set "Email:ApiKey" "SG.secret..."

# Production: Azure Key Vault or environment variables
az keyvault create -n my-keyvault -g taskmanager-rg
az keyvault secret set --vault-name my-keyvault --name "DbPassword" --value "..."
```

```csharp
// Program.cs — load from Key Vault in production
if (!app.Environment.IsDevelopment())
{
    var keyVaultUri = builder.Configuration["KeyVault:Uri"]!;
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
}
```

---

## Performance: N+1 Queries vs Eager Loading

One of the most common production bugs — spotted in the Task Manager:

```csharp
// BAD — N+1: 1 query for tasks + 1 per task for category = 101 queries for 100 tasks
var tasks = await _db.Tasks.Where(t => t.UserId == userId).ToListAsync();
foreach (var task in tasks)
    Console.WriteLine(task.Category.Name); // lazy load fires here — DANGER

// GOOD — 2 queries total: tasks + LEFT JOIN categories
var tasks = await _db.Tasks
    .Include(t => t.Category)
    .Where(t => t.UserId == userId)
    .ToListAsync();
```

Enable query logging in development to catch N+1 early:

```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

---

## Email Confirmation (Real Production Pattern)

```csharp
// AccountController.cs — after CreateAsync succeeds:
var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
var confirmUrl = Url.Action("ConfirmEmail", "Account",
    new { userId = user.Id, token }, Request.Scheme);
await _emailService.SendConfirmationAsync(user.Email!, confirmUrl!);

// GET /account/confirm-email?userId=...&token=...
[HttpGet("confirm-email")]
public async Task<IActionResult> ConfirmEmail(string userId, string token)
{
    var user = await _userManager.FindByIdAsync(userId);
    if (user is null) return NotFound();
    var result = await _userManager.ConfirmEmailAsync(user, token);
    ViewBag.Success = result.Succeeded;
    return View();
}
```

---

## Integration Tests — Testing the Full Stack

```csharp
// Tests/TaskManagerTests.cs
public class TaskIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TaskIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder => {
            builder.ConfigureServices(services => {
                // Swap real DB for in-memory
                var descriptor = services.Single(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                services.Remove(descriptor);
                services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("TestDb"));
            });
        }).CreateClient();
    }

    [Fact]
    public async Task GetTasks_Unauthenticated_RedirectsToLogin()
    {
        var response = await _client.GetAsync("/tasks");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/account/login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Register_ValidUser_RedirectsToDashboard()
    {
        var form = new Dictionary<string, string> {
            ["Email"] = "test@example.com",
            ["DisplayName"] = "Test User",
            ["Password"] = "Test@1234",
            ["ConfirmPassword"] = "Test@1234"
        };
        var response = await _client.PostAsync("/account/register", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
```

---

## Security Hardening Checklist

The Task Manager already does most of this, but verify:

```csharp
// 1. HTTPS enforced
app.UseHttpsRedirection();
app.UseHsts(); // in production

// 2. Anti-forgery tokens on all state-changing forms
[ValidateAntiForgeryToken] // on all POST/PUT/DELETE actions

// 3. User-scoped data (never expose other users' records)
.Where(t => t.UserId == GetUserId())

// 4. Soft delete (don't permanently destroy data)
task.IsDeleted = true; // instead of _db.Tasks.Remove(task)

// 5. Input validation on both client and server
[Required, StringLength(200)] // model annotations
if (!ModelState.IsValid) return View(vm); // server check

// 6. No sensitive data in logs
_logger.LogInformation("Task {Id} created", task.Id); // NOT task.UserPassword

// 7. Content Security Policy (add after UseStaticFiles)
app.Use(async (context, next) => {
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self' cdn.jsdelivr.net; style-src 'self' cdn.jsdelivr.net";
    await next();
});
```

---

## What Real Companies Use This Stack For

- **GitHub** — early versions used ASP.NET MVC
- **Stack Overflow** — ASP.NET MVC with LINQ-to-SQL, later EF Core
- **Microsoft's own portals** — Azure Portal, Dev Center
- **Enterprise LOB apps** — HR systems, inventory management, dashboards
- Any team that prefers server-rendered HTML with occasional API endpoints

---

## Where to Go From Here

| Area | Technology | Next tutorial |
|------|-----------|---------------|
| Frontend SPA | React + TypeScript | consuming your `/api/tasks` endpoint |
| Real-time | SignalR | live task updates without page reload |
| Caching | Redis + `IDistributedCache` | scale beyond a single server |
| Background jobs | Hangfire or Quartz.NET | email reminders, recurring reports |
| Testing | xUnit + NSubstitute | unit test all services, integration test controllers |
| Observability | Application Insights + Serilog | structured logging, distributed tracing |
| Containers | Docker + `docker-compose` | consistent dev/prod environment |
| CI/CD | GitHub Actions | auto-deploy on push to main |

The foundation you built in 15 days is exactly what you need to add any of these.
