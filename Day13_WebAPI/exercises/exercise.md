# Day 13 Exercises — Web API

---

## Exercise 1 — Add API Controller to MVC Project

**Task:** Add a `TasksApiController` to your existing MVC project:
1. Create `Controllers/Api/TasksApiController.cs`
2. Implement: GET all, GET by id, POST create, PUT update, DELETE
3. Add Swagger to `Program.cs`
4. Run the app and test via Swagger UI at `/swagger`

**Expected result:** All 5 endpoints working. Swagger shows them with request/response schemas.

---

## Exercise 2 — Design REST Routes for a Blog

**Task:** Design (write code for) a `PostsApiController`:
- GET  `/api/posts` — all published posts (with optional `?tag=csharp`)
- GET  `/api/posts/{slug}` — post by URL slug
- GET  `/api/posts/{id}/comments` — comments for a post
- POST `/api/posts/{id}/comments` — add a comment
- POST `/api/posts` — create post (admin only — `[Authorize(Roles = "Admin")]`)
- PUT  `/api/posts/{id}` — update post
- DELETE `/api/posts/{id}` — soft delete

Write the controller with proper status codes even if the DB operations use a static list.

---

## Exercise 3 — API Stats Endpoint

**Task:** Add `GET /api/tasks/stats` that returns:
```json
{
  "total": 15,
  "completed": 8,
  "pending": 7,
  "overdue": 3,
  "byPriority": {
    "1": 2,
    "2": 5,
    "3": 4,
    "4": 3,
    "5": 1
  },
  "completionRate": 53.3
}
```

Use LINQ aggregates: `.Count()`, `.GroupBy()`, `.ToDictionary()`.

---

## Exercise 4 — HttpClient Consumer

**Task:** In your MVC project, create a `WeatherController` that:
1. Uses `IHttpClientFactory` to call the Open-Meteo free weather API
2. Displays current temperature for a hardcoded city
3. Caches the result for 10 minutes using `IMemoryCache`

API: `https://api.open-meteo.com/v1/forecast?latitude=51.5&longitude=-0.1&current_weather=true` (London)

**Hint:** 
```csharp
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
```

---

## Exercise 5 — API Versioning and Documentation

**Task:** Add two versions of the tasks API:
- `/api/v1/tasks` — returns basic DTOs (Id, Title, IsCompleted)
- `/api/v2/tasks` — returns enhanced DTOs (all fields + category name + priority label)

Use route prefixes:
```csharp
[Route("api/v1/tasks")]
public class TasksV1ApiController : ControllerBase { ... }

[Route("api/v2/tasks")]
public class TasksV2ApiController : ControllerBase { ... }
```

Add Swagger documentation comments:
```csharp
/// <summary>Get all tasks (basic)</summary>
/// <remarks>Returns Id, Title, and IsCompleted only</remarks>
[HttpGet]
[ProducesResponseType(typeof(IEnumerable<TaskDtoV1>), 200)]
```

Enable XML comments in Swagger.
