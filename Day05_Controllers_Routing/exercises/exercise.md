# Day 05 Exercises — Controllers & Routing

**Setup:** Use a real MVC project for exercises 2–5: `dotnet new mvc -n Day05Exercise`

---

## Exercise 1 — Route Table Design

**Task:** Design the route table for a blog application. Write out (on paper or in a markdown file) the URL, HTTP method, controller, and action for:
- List all published posts
- View a single post by ID
- Show create form
- Submit create form
- Show edit form for post ID
- Submit edit form
- Delete a post
- List posts by tag (e.g., `/posts/tag/csharp`)
- Search posts (`/posts?q=linq`)
- Admin: list all posts including drafts (`/admin/posts`)

**Expected output:** A table with: URL | Method | Controller | Action | Notes

**Hint:** Decide whether to use conventional routing or attribute routing. For `/admin/*` routes, consider a separate `AdminPostsController`.

---

## Exercise 2 — CRUD Controller (Real MVC)

**Task:** In your MVC project, create a `BooksController` with:
- `Index()` — lists all books from a static `List<Book>`
- `Details(int id)` — shows one book or NotFound
- `Create()` GET — shows empty form
- `Create(Book model)` POST — adds book, redirects to Index
- `Delete(int id)` POST — removes book, redirects to Index

For now, use a static in-memory list (no database yet). The `Book` model: `Id, Title, Author, Year, Price`.

**Expected result:** You can navigate to `/Books`, see a list, click to `/Books/5`, go to `/Books/create`, submit a form, and see the new book in the list.

**Hint:** Start with the controller skeleton, then create views one at a time. `Views/Books/Index.cshtml` first.

---

## Exercise 3 — Attribute Routing

**Task:** Create a `ProductsController` using ONLY attribute routing (no conventional routing for this controller). Implement:
- `GET /catalog` — list of products
- `GET /catalog/{id:int}` — product detail
- `GET /catalog/category/{name}` — products by category
- `GET /catalog/search` — search via query string `?q=laptop&maxPrice=500`
- `POST /catalog/{id:int}/review` — add a review (just log it for now)

Add `[Route("catalog")]` to the controller class.

**Expected result:** Each URL maps to the right action. Test by navigating in browser.

---

## Exercise 4 — Return Types Exploration

**Task:** In a controller, create actions that return each of these:
1. `View()` with model data
2. `Json(object)` — return a list of products as JSON (navigate to the URL in browser, you'll see JSON)
3. `RedirectToAction("Index")` — triggers after a fake "create"
4. `NotFound()` — when id doesn't exist
5. `Content("Hello plain text", "text/plain")` — plain text response

**Expected result:** Navigating to each URL returns the correct type of response.

---

## Exercise 5 — Query String Filtering

**Task:** Create `TasksController.Index()` that accepts:
- `filter` (string?): "all", "pending", "completed"
- `priority` (string?): "low", "medium", "high"
- `page` (int, default 1)

Use a static list of 10 `TaskItem` objects with varied IsCompleted and Priority values.

Apply the filters in order and show only the matching tasks, with `ViewBag.CurrentFilter` for the view.

**Expected result:** 
- `/tasks` → shows all 10
- `/tasks?filter=pending` → shows only incomplete
- `/tasks?filter=pending&priority=high` → shows incomplete high-priority
- `/tasks?page=2` → shows second page (5 per page)
