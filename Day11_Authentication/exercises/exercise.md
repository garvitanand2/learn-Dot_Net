# Day 11 Exercises — Authentication & Authorization

---

## Exercise 1 — Set Up Identity

**Task:** Add ASP.NET Core Identity to your MVC project:
1. `dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore`
2. Create `ApplicationUser : IdentityUser` with a `FullName` field
3. Change `AppDbContext` to inherit from `IdentityDbContext<ApplicationUser>`
4. Register Identity in `Program.cs`
5. Add migration: `dotnet ef migrations add AddIdentity`
6. Apply: `dotnet ef database update`
7. Add `app.UseAuthentication()` and `app.UseAuthorization()` to middleware

**Expected result:** App still runs. New tables `AspNetUsers`, `AspNetRoles` etc. are created.

---

## Exercise 2 — Register & Login Pages

**Task:** Create an `AccountController` with Register and Login:
- Register: `RegisterViewModel` (FullName, Email, Password, ConfirmPassword)
- Login: `LoginViewModel` (Email, Password, RememberMe bool)
- After Register: sign in and redirect to Home
- After Login: redirect to `returnUrl` if provided, else Home
- Show Identity errors (email taken, password requirements) on the form

Test: Create an account and log in.

---

## Exercise 3 — Protect the Tasks Controller

**Task:**
1. Add `[Authorize]` to the `TasksController` class
2. Add `UserId` property to `TaskItem` model
3. In Create POST, set `task.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!`
4. In Index, filter: `.Where(t => t.UserId == currentUserId)`
5. In Edit and Delete, verify task belongs to current user before allowing

**Expected result:** Unauthenticated users are redirected to login. Each user only sees their own tasks.

---

## Exercise 4 — Add Roles

**Task:**
1. Create an "Admin" role on startup if it doesn't exist
2. Create a seed admin user (email: admin@taskmanager.com, password: Admin@123)
3. Create an `AdminController` with `[Authorize(Roles = "Admin")]`
4. Admin can see ALL users' tasks
5. In `_Layout.cshtml`, show an "Admin" nav link only for admins:
   ```razor
   @if (User.IsInRole("Admin")) {
       <a asp-controller="Admin" asp-action="Index">Admin</a>
   }
   ```

---

## Exercise 5 — Profile Page

**Task:** Create a `ProfileController` (`[Authorize]`) with:
- `Index()` — shows current user's profile (FullName, Email, joined date)
- `Edit()` GET — shows edit form for FullName and optional avatar URL
- `Edit(vm)` POST — updates the user via `UserManager.UpdateAsync(user)`
- `ChangePassword()` GET/POST — uses `UserManager.ChangePasswordAsync(user, oldPwd, newPwd)`

In the nav bar, show the user's name with a link to their profile:
```razor
<a asp-controller="Profile" asp-action="Index">@User.Identity?.Name</a>
```
