# Day 09 Exercises — EF Core CRUD

**Setup:** Continue with your MVC project from Day 08.

---

## Exercise 1 — Complete CRUD Controller

**Task:** Build a complete `TasksController` with real EF Core operations:
- `Index()` — list all tasks, ordered by CreatedAt descending, include Category
- `Details(int id)` — single task with category, return NotFound if missing
- `Create()` GET — form view with categories in ViewBag
- `Create(TaskItem model)` POST — validate, add to DB, redirect
- `Edit(int id)` GET — load task, show edit form
- `Edit(int id, TaskItem model)` POST — load existing, update fields, save
- `Delete(int id)` POST — load, remove, redirect

**Expected result:** Full working CRUD at `/Tasks`. You can create, read, edit, and delete tasks.

---

## Exercise 2 — Filtering and Sorting

**Task:** Enhance `TasksController.Index()` to accept query parameters:
- `status` ("all", "pending", "completed")
- `priority` (int, 1–5)  
- `categoryId` (int?)
- `sort` ("date", "priority", "title")

Build the LINQ query dynamically:
```csharp
var query = _db.Tasks.Include(t => t.Category).AsQueryable();
if (status == "pending")   query = query.Where(t => !t.IsCompleted);
// ... etc
var sorted = sort switch { "priority" => query.OrderByDescending(t => t.Priority), ... };
var tasks = await sorted.ToListAsync();
```

Pass filter state back to the view via ViewBag so the form shows current selections.

---

## Exercise 3 — Pagination

**Task:** Add pagination to the task list:
- Page size: 5 items per page
- Accept `page` query parameter (default 1)
- Show page navigation: "< Previous | Page 2 of 4 | Next >"
- Show total task count

```csharp
int totalCount = await query.CountAsync();
int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
var tasks = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

var vm = new TaskIndexViewModel {
    Tasks = tasks, CurrentPage = page,
    TotalPages = totalPages, TotalCount = totalCount
};
```

---

## Exercise 4 — Batch Operations

**Task:** Add these actions to `TasksController`:
1. `POST /tasks/complete-all` — mark all pending tasks as completed
2. `POST /tasks/delete-completed` — delete all completed tasks
3. `GET /tasks/overdue` — list tasks where DueDate < today and IsCompleted = false

Use `ExecuteUpdateAsync` for bulk update (EF Core 7+) or load-modify-save.

**Expected result:** 
- "Complete All" button on Index marks all tasks done
- "Delete Completed" removes them
- `/Tasks/overdue` shows the overdue list

---

## Exercise 5 — Include and Related Data

**Task:** Create a `CategoryController` with:
- `Index()` — list categories with task count per category
- `Details(int id)` — show category with ALL its tasks, grouped by completion status

```csharp
// Include tasks in category
var category = await _db.Categories
    .Include(c => c.Tasks)
    .FirstOrDefaultAsync(c => c.Id == id);

// Pass to ViewModel
var vm = new CategoryDetailViewModel {
    Category = category,
    CompletedTasks = category.Tasks.Where(t => t.IsCompleted).ToList(),
    PendingTasks   = category.Tasks.Where(t => !t.IsCompleted).ToList()
};
```

**Expected result:** Category detail page shows "Work (3 complete, 5 pending)".
