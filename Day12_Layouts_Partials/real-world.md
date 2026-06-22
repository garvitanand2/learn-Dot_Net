# Day 12 — Real-World Context: Layouts, Partials & ViewComponents in Production

## When to Use Each

| Tool | Use when |
|------|----------|
| `_Layout.cshtml` | Shared chrome: nav, footer, flash messages, common CSS/JS |
| Partial View | Reusable HTML with data already in the current model (table row, card) |
| ViewComponent | Reusable UI that needs its OWN database query (cart count, notifications) |
| `@section` | Page-specific CSS or JS that belongs in `<head>` or end of `<body>` |

---

## Cart Summary ViewComponent (E-Commerce)

```csharp
// Common in every e-commerce site — shows cart item count in nav without polluting every controller
public class CartSummaryViewComponent : ViewComponent
{
    private readonly ICartService _cart;
    private readonly IHttpContextAccessor _http;

    public CartSummaryViewComponent(ICartService cart, IHttpContextAccessor http)
    { _cart = cart; _http = http; }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var sessionId = _http.HttpContext!.Session.GetString("CartId");
        var count = sessionId != null ? await _cart.GetItemCountAsync(sessionId) : 0;
        return View(count);
    }
}
```

```razor
@* Views/Shared/Components/CartSummary/Default.cshtml *@
@model int
<a asp-controller="Cart" asp-action="Index" class="nav-link position-relative">
    Cart
    @if (Model > 0) {
        <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">
            @Model
        </span>
    }
</a>
```

```razor
@* _Layout.cshtml — injected in nav, runs every request *@
@await Component.InvokeAsync("CartSummary")
```

---

## Multi-Tenant Layout Switching

SaaS apps often let customers white-label the UI:

```razor
@* _ViewStart.cshtml — pick layout based on tenant *@
@{
    var tenant = ViewContext.HttpContext.Items["TenantId"]?.ToString();
    Layout = tenant switch {
        "acme"     => "_AcmeLayout",
        "globocorp" => "_GlobocorpLayout",
        _          => "_Layout"
    };
}
```

---

## Partial View for Email Templates

Partial views aren't just for web pages — they're used for HTML email templates:

```csharp
// EmailService.cs
public async Task<string> RenderEmailAsync(string viewName, object model)
{
    // Uses the same Razor engine to render a partial to a string
    var result = await _razorRenderer.RenderViewToStringAsync(viewName, model);
    return result;
}

// Usage
string emailHtml = await _emailService.RenderEmailAsync("_TaskDueReminderEmail", task);
await _mailClient.SendAsync(task.AssignedTo!.Email, "Task Due Tomorrow", emailHtml);
```

The email template is `Views/Emails/_TaskDueReminderEmail.cshtml` — a regular Razor partial.

---

## Connecting to Future Days

- **Day 13:** API controllers return JSON, not views — they have no use for layouts or partials. But they still use the same middleware pipeline you configured in earlier days.
- **Day 14:** ViewComponents use constructor injection — the same DI pattern you'll master in Day 14. `CategoryStatsViewComponent(AppDbContext db)` IS dependency injection.
- **Day 15:** The capstone uses a Layout with a notification ViewComponent, task card partials for the list, and sections for page-specific JS.
