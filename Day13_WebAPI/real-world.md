# Day 13 — Real-World Context: Web APIs in Production

## When Your App Needs a REST API

Most modern web apps have BOTH an MVC frontend and a REST API:
- Mobile apps consume the API (React Native, Flutter)
- SPAs (React, Vue) call the API for data
- Third-party integrations (Zapier, n8n, partner systems)
- The MVC views themselves can call the API for dynamic updates

---

## API Versioning — Production Pattern

```csharp
// Program.cs
builder.Services.AddApiVersioning(opt => {
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ReportApiVersions = true;
    opt.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version")
    );
});

// Controllers
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tasks")]
public class TasksV1Controller : ControllerBase { ... }

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/tasks")]
public class TasksV2Controller : ControllerBase { ... }
```

---

## Global Error Handling for APIs

```csharp
// Program.cs — catch unhandled exceptions and return JSON
app.UseExceptionHandler(exApp => {
    exApp.Run(async ctx => {
        ctx.Response.StatusCode = 500;
        ctx.Response.ContentType = "application/json";
        var error = ctx.Features.Get<IExceptionHandlerFeature>();
        await ctx.Response.WriteAsJsonAsync(new {
            message = "An unexpected error occurred",
            traceId = Activity.Current?.Id ?? ctx.TraceIdentifier
        });
        // Log the real exception (don't expose to client)
    });
});
```

---

## Rate Limiting (Production Security)

```csharp
builder.Services.AddRateLimiter(opt => {
    opt.AddFixedWindowLimiter("api", limiterOpt => {
        limiterOpt.PermitLimit = 100;            // 100 requests
        limiterOpt.Window = TimeSpan.FromMinutes(1);  // per minute
        limiterOpt.QueueLimit = 0;               // no queuing
    });
});

app.UseRateLimiter();

[HttpGet, EnableRateLimiting("api")]
public async Task<IActionResult> GetAll() { ... }
```

---

## Connecting to Future Days

- **Day 14:** The `TasksApiController` constructor receives `ITaskService` instead of `AppDbContext` directly. The controller doesn't know or care HOW tasks are stored — just that the service returns them.
- **Day 15:** The capstone has a `GET /api/tasks` endpoint. It's the same EF Core query from Day 09, wrapped in the API controller structure from today.
