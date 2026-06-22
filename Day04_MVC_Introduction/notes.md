# Day 04 — .NET & ASP.NET MVC Introduction

**Time estimate:** 60–75 minutes  
**Daily goal:** Understand what MVC is, create your first ASP.NET MVC project, and trace a request from browser to response.

---

## What is MVC?

MVC (Model-View-Controller) is an architectural pattern that separates an application into three roles:

| Component | Role | Analogy |
|-----------|------|---------|
| **Model** | Data and business logic | The kitchen — where food is prepared |
| **View** | Presentation (HTML) | The dining room — where food is served |
| **Controller** | Orchestrator | The waiter — takes orders, coordinates kitchen and dining room |

> **Restaurant analogy:** You (browser) tell the waiter (Controller) what you want. The waiter goes to the kitchen (Model) to get the data/food. The waiter brings it back and presents it nicely (View) on the table for you to consume.

The point of this separation: you can change how data is displayed (View) without changing how it's stored (Model). You can change storage (Model) without breaking the UI (View). The Controller is the thin glue layer.

---

## The ASP.NET MVC Request Lifecycle

Here's what happens when a browser requests `https://myapp.com/tasks/5`:

```
Browser → HTTP GET /tasks/5
    ↓
[1] Kestrel (web server) receives the TCP connection
    ↓
[2] Middleware pipeline runs in order:
    - UseHttpsRedirection
    - UseStaticFiles  (checks if /tasks/5 is a file — it's not)
    - UseRouting      (matches the URL to a route pattern)
    - UseAuthentication (reads cookie/token, populates User)
    - UseAuthorization  (checks [Authorize] attribute)
    ↓
[3] Router selects: TasksController → Details(id: 5)
    ↓
[4] Model binding: id = 5 (from URL segment)
    ↓
[5] Controller action runs: fetches TaskItem from database
    ↓
[6] View engine (Razor) renders Details.cshtml with the model
    ↓
[7] HTML response sent back to browser
    ↓
Browser renders the HTML
```

---

## MVC Project Folder Structure

After `dotnet new mvc -n MyApp`:

```
MyApp/
├── Controllers/                  ← Your Controller classes go here
│   └── HomeController.cs
├── Models/                       ← Your Model classes go here
│   └── ErrorViewModel.cs
├── Views/                        ← Your Razor views go here
│   ├── Home/                     ← One folder per controller
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   └── Shared/                   ← Shared layouts and partials
│       ├── _Layout.cshtml        ← Master page (header/nav/footer)
│       └── _ViewImports.cshtml   ← @using, @addTagHelper directives
├── wwwroot/                      ← Static files (CSS, JS, images)
│   ├── css/
│   ├── js/
│   └── lib/                      ← Bootstrap, jQuery
├── appsettings.json              ← Configuration (connection strings, etc.)
├── Program.cs                    ← Application entry point
└── MyApp.csproj                  ← Project file (packages, target framework)
```

---

## Program.cs — The Middleware Pipeline

```csharp
// Program.cs — the application entry point and configuration
var builder = WebApplication.CreateBuilder(args);  // create builder

// ── SERVICE REGISTRATION ──
// Services are capabilities you want to use (registered before Build())
builder.Services.AddControllersWithViews();  // enables MVC

// ── BUILD ──
var app = builder.Build();  // build the web application

// ── MIDDLEWARE PIPELINE ──
// Middleware runs on EVERY request, in ORDER
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");  // catch unhandled exceptions
    app.UseHsts();                           // add HSTS header for HTTPS
}

app.UseHttpsRedirection();   // redirect HTTP → HTTPS
app.UseStaticFiles();        // serve files from wwwroot/
app.UseRouting();            // enable URL routing
app.UseAuthentication();     // [Day 11] read identity from cookie
app.UseAuthorization();      // [Day 11] enforce [Authorize] attribute

// ── ROUTE CONFIGURATION ──
// {controller=Home} means "Home" is default if no controller in URL
// {action=Index}    means "Index" is default action
// {id?}            means id is optional
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();  // start listening for requests
```

---

## Creating Your First MVC Project

```bash
# 1. Create the project
dotnet new mvc -n TaskManager

# 2. Enter the directory
cd TaskManager

# 3. Run it
dotnet run

# Or with hot reload (auto-restarts on file changes):
dotnet watch run
```

Open `https://localhost:5001` in your browser. You should see the default MVC home page.

---

## The Default HomeController

Open `Controllers/HomeController.cs`:

```csharp
public class HomeController : Controller
{
    // Logger is injected via DI (Day 14 topic, but note how it works)
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // GET /  or  GET /Home  or  GET /Home/Index
    public IActionResult Index()
    {
        return View();  // looks for Views/Home/Index.cshtml
    }

    // GET /Home/Privacy
    public IActionResult Privacy()
    {
        return View();  // looks for Views/Home/Privacy.cshtml
    }

    // Used for error pages
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
```

---

## Add Your First Page

1. Add an action to `HomeController`:
```csharp
public IActionResult About()
{
    ViewBag.Message = "This is the Task Manager app";
    return View();
}
```

2. Create `Views/Home/About.cshtml`:
```html
<h1>About</h1>
<p>@ViewBag.Message</p>
```

3. Navigate to `https://localhost:5001/Home/About` — you'll see your new page.

---

## Key Takeaways

- MVC separates concerns: Model (data), View (display), Controller (orchestration)
- Every HTTP request goes through the middleware pipeline in order
- URL pattern `{controller}/{action}/{id?}` maps to `ControllerName.Action(id)` by convention
- `Program.cs` has two phases: service registration (`builder.Services.Add...`) and middleware pipeline (`app.Use...`)
- Controllers inherit from `Controller`; action methods return `IActionResult`
- Views live in `Views/{ControllerName}/{ActionName}.cshtml`
- Static files (CSS, images, JS) go in `wwwroot/`

---

**Tomorrow Preview:** Day 05 goes deep on Controllers — return types, attribute routing, route parameters, and how to handle GET vs POST differently.
