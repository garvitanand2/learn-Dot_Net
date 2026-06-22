# Day 10 Exercises — Forms & Model Binding

---

## Exercise 1 — Complete Task Create Form

**Task:** In your MVC project, create a complete task creation form with:
- Title (text input)
- Description (textarea — use `[DataType(DataType.MultilineText)]`)
- Priority (1–5 select dropdown)
- Due Date (date picker)
- Category (select from DB)
- IsCompleted (checkbox)

Handle both GET (show empty form) and POST (validate, save, redirect). Show validation errors inline.

**Expected result:** Form at `/Tasks/Create`. Submitting valid data creates a task and shows "Task created!" flash message on the list page.

---

## Exercise 2 — Contact Form (No Database)

**Task:** Create a `ContactController` with a contact form that:
- Has fields: Name, Email, Subject, Message, Priority (radio: Low/Medium/High)
- On POST: validates the form, then stores in `TempData["ContactSubmission"]` as a string (no DB needed)
- Redirects to `/Contact/Confirmation` which shows the submitted data from TempData

**Hint:** You can store complex data in TempData by serializing to JSON: `TempData["Data"] = JsonSerializer.Serialize(vm);`

---

## Exercise 3 — Edit Form with Prepopulated Values

**Task:** Create the edit form for tasks. The form must:
1. Load the existing task data and pre-fill all fields
2. After POST, update only the user-editable fields (not CreatedAt, UserId, etc.)
3. If another user's task ID is requested, return Forbid()
4. Show a success message after saving

**Hint:** Use `[Bind("Id,Title,Description,Priority,DueDate,CategoryId,IsCompleted")]` in the POST action.

---

## Exercise 4 — Multi-Model Form

**Task:** Create a "Create Task with New Category" form where users can:
- Either select an existing category from a dropdown
- OR type a new category name (if new name is provided, use it instead of selected id)

Controller logic:
```csharp
if (!string.IsNullOrEmpty(vm.NewCategoryName)) {
    var cat = new Category { Name = vm.NewCategoryName };
    _db.Categories.Add(cat);
    await _db.SaveChangesAsync();
    task.CategoryId = cat.Id;
} else {
    task.CategoryId = vm.CategoryId;
}
```

---

## Exercise 5 — CSRF Attack Simulation

**Task:** In a console simulation, demonstrate:
1. **Without anti-forgery:** Show how a malicious form from a different origin could trigger a deletion by just knowing the task ID
2. **With anti-forgery:** Show why the same request fails — the token is missing/invalid

Then, in your MVC project:
- Try removing `[ValidateAntiForgeryToken]` from a Delete action
- Try removing `@Html.AntiForgeryToken()` from a form while keeping `[ValidateAntiForgeryToken]` — what error do you get?

Write a short note about what you observed.
