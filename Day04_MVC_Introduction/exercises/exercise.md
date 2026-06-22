# Day 04 Exercises — MVC Introduction

**Setup:** For exercises 1–3, use the console app approach (simulate MVC).  
For exercises 4–5, create a real MVC project: `dotnet new mvc -n Day04Exercise`

---

## Exercise 1 — Model Design

**Task:** Design models for a blog application. Create these model classes:
- `BlogPost`: Id, Title, Content (string), AuthorName, PublishedAt (DateTime?), IsPublished (bool), Tags (List<string>)
- `Comment`: Id, PostId (int), AuthorName, Body, CreatedAt
- `Author`: Id, Name, Email, Bio (nullable string), PostCount (computed from list)

Add a method to `BlogPost`: `string GetExcerpt(int maxLength)` that returns the first `maxLength` characters of Content followed by "..." if truncated.

**Expected output:**
```
Post: 'Getting Started with C#' by Alice (Published: Jun 01 2025)
Excerpt: Getting Started with C# is a comprehensive guide...
Tags: csharp, dotnet, beginners
Comments: 2
```

**Hint:** Use object initializer syntax to create instances with realistic data.

---

## Exercise 2 — Controller Simulation

**Task:** Create a `BlogController` class (not inheriting Controller yet — just a plain class) with these methods:
- `IEnumerable<BlogPost> Index()` — returns all published posts
- `BlogPost? Details(int id)` — returns post by id or null
- `void Create(BlogPost post)` — adds post to repository
- `bool Delete(int id)` — removes post, returns true if found

Use an `InMemoryBlogRepository` with a `List<BlogPost>`.

**Expected output:**
```
Published posts: 2
Post #1 found: 'Getting Started with C#'
Post #99: Not found
After delete: 1 post remains
```

---

## Exercise 3 — Middleware Pipeline Order

**Task:** Build a middleware pipeline simulator. Create 5 middlewares:
1. `RequestLogger` — logs "Request: {url}"
2. `AuthChecker` — if url contains "/admin" and user not admin, print "403 Forbidden" and stop
3. `CacheChecker` — if url contains "/cached/", print "Cache hit! Serving cached response" and stop
4. `RateLimiter` — if request count > 3 from same "IP", print "429 Too Many Requests" and stop
5. `AppHandler` — prints "Handled by application"

Simulate these 4 requests:
1. `GET /home` (regular user)
2. `GET /admin/dashboard` (not admin)
3. `GET /cached/products` (cached)
4. `GET /home` (4th request from same IP — rate limited)

**Expected output:**
```
--- Request 1: /home ---
[Logger] Request: /home
[Auth] Public route, OK
[Cache] Not cached
[RateLimit] 1/3 requests OK
[App] Handled by application

--- Request 2: /admin/dashboard ---
[Logger] Request: /admin/dashboard
[Auth] 403 Forbidden ← stops here

--- Request 3: /cached/products ---
[Logger] Request: /cached/products
[Auth] Public route, OK
[Cache] Cache hit! Serving cached response ← stops here

--- Request 4: /home ---
[Logger] Request: /home
[Auth] Public route, OK
[Cache] Not cached
[RateLimit] 429 Too Many Requests ← stops here
```

---

## Exercise 4 — Real MVC: Add a Page

**Task:** In a real `dotnet new mvc` project:
1. Add action `Contact()` to `HomeController` that passes `ViewBag.PageTitle = "Contact Us"` and a list of contact methods via `ViewBag.Contacts`
2. Create `Views/Home/Contact.cshtml` that displays the title and lists contact methods
3. Add a nav link in `_Layout.cshtml` pointing to the Contact page

**Expected result:** Visiting `/Home/Contact` shows a page with contacts listed.

**Hint:** `ViewBag` is dynamic — you can assign any property name you like. In the view, access it as `@ViewBag.PageTitle`.

---

## Exercise 5 — Real MVC: Explore the Pipeline

**Task:** In your MVC project, do the following experiments and note what happens:
1. Remove `app.UseStaticFiles()` from Program.cs — what happens when you load the page? (CSS breaks)
2. Re-add it. Now change the default route from `{controller=Home}/{action=Index}` to `{controller=Tasks}/{action=Index}` — what happens when you visit `/`?
3. Revert the route. Create a `TasksController` with just an `Index()` action returning a simple View. Create the corresponding view. Navigate to `/Tasks`.

Write a short `exercise5-notes.md` documenting what you observed for experiments 1 and 2.

**Expected result:** You understand that middleware ORDER and route configuration are critical to how requests are handled.
