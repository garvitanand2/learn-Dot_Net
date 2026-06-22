// Day 04 — MVC Introduction Solutions (Exercises 1–3, console simulation)

// ── SOLUTION 1 — Model Design ─────────────────────────────────────────────────
Console.WriteLine("── Exercise 1: Blog Models ──");

var post1 = new BlogPost
{
    Id = 1,
    Title = "Getting Started with C#",
    Content = "Getting Started with C# is a comprehensive guide to learning the language from scratch. We cover variables, types, OOP, and more.",
    AuthorName = "Alice",
    PublishedAt = new DateTime(2025, 6, 1),
    IsPublished = true,
    Tags = new List<string> { "csharp", "dotnet", "beginners" }
};

post1.Comments.Add(new Comment { Id = 1, PostId = 1, AuthorName = "Bob", Body = "Great article!", CreatedAt = DateTime.Today });
post1.Comments.Add(new Comment { Id = 2, PostId = 1, AuthorName = "Carol", Body = "Very helpful.", CreatedAt = DateTime.Today });

Console.WriteLine($"Post: '{post1.Title}' by {post1.AuthorName} (Published: {post1.PublishedAt:MMM dd yyyy})");
Console.WriteLine($"Excerpt: {post1.GetExcerpt(50)}");
Console.WriteLine($"Tags: {string.Join(", ", post1.Tags)}");
Console.WriteLine($"Comments: {post1.Comments.Count}");

class BlogPost
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string AuthorName { get; set; } = "";
    public DateTime? PublishedAt { get; set; }
    public bool IsPublished { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();

    public string GetExcerpt(int maxLength) =>
        Content.Length > maxLength ? Content[..maxLength] + "..." : Content;
}

class Comment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public string AuthorName { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

// ── SOLUTION 2 — Controller Simulation ───────────────────────────────────────
Console.WriteLine("\n── Exercise 2: BlogController Simulation ──");

var repo = new InMemoryBlogRepository();
repo.Add(new BlogPost { Id = 1, Title = "Getting Started with C#", IsPublished = true, AuthorName = "Alice", Content = "Intro..." });
repo.Add(new BlogPost { Id = 2, Title = "Advanced LINQ Patterns", IsPublished = true, AuthorName = "Bob", Content = "LINQ..." });
repo.Add(new BlogPost { Id = 3, Title = "Draft: MVC Tips", IsPublished = false, AuthorName = "Alice", Content = "Draft..." });

var blogCtrl = new BlogController(repo);

var published = blogCtrl.Index().ToList();
Console.WriteLine($"Published posts: {published.Count}");

var found = blogCtrl.Details(1);
Console.WriteLine($"Post #1 found: '{found?.Title ?? "null"}'");

var notFound = blogCtrl.Details(99);
Console.WriteLine($"Post #99: {(notFound == null ? "Not found" : notFound.Title)}");

blogCtrl.Delete(2);
Console.WriteLine($"After delete: {blogCtrl.Index().Count()} post remains");

class InMemoryBlogRepository
{
    private List<BlogPost> _posts = new();
    public void Add(BlogPost p) => _posts.Add(p);
    public IEnumerable<BlogPost> GetAll() => _posts;
    public BlogPost? GetById(int id) => _posts.FirstOrDefault(p => p.Id == id);
    public bool Remove(int id) { var p = GetById(id); if (p != null) { _posts.Remove(p); return true; } return false; }
}

class BlogController
{
    private readonly InMemoryBlogRepository _repo;
    public BlogController(InMemoryBlogRepository repo) => _repo = repo;
    public IEnumerable<BlogPost> Index() => _repo.GetAll().Where(p => p.IsPublished);
    public BlogPost? Details(int id) => _repo.GetById(id);
    public void Create(BlogPost post) => _repo.Add(post);
    public bool Delete(int id) => _repo.Remove(id);
}

// ── SOLUTION 3 — Middleware Pipeline ─────────────────────────────────────────
Console.WriteLine("\n── Exercise 3: Middleware Pipeline ──");

int requestCount = 0;

var middlewares = new List<(string Name, Func<(string url, bool isAdmin), bool> Handler)>
{
    ("Logger",    req => { Console.WriteLine($"  [Logger] Request: {req.url}"); return true; }),
    ("Auth",      req => {
        if (req.url.Contains("/admin") && !req.isAdmin) {
            Console.WriteLine("  [Auth] 403 Forbidden"); return false;
        }
        Console.WriteLine("  [Auth] Public route, OK"); return true;
    }),
    ("Cache",     req => {
        if (req.url.Contains("/cached/")) {
            Console.WriteLine("  [Cache] Cache hit! Serving cached response"); return false;
        }
        Console.WriteLine("  [Cache] Not cached"); return true;
    }),
    ("RateLimit", req => {
        requestCount++;
        if (requestCount > 3) {
            Console.WriteLine("  [RateLimit] 429 Too Many Requests"); return false;
        }
        Console.WriteLine($"  [RateLimit] {requestCount}/3 requests OK"); return true;
    }),
    ("App",       req => { Console.WriteLine("  [App] Handled by application"); return true; }),
};

void SimulateRequest(string url, bool isAdmin = false, int num = 0)
{
    Console.WriteLine($"\n--- Request {num}: {url} ---");
    foreach (var (name, handler) in middlewares)
        if (!handler((url, isAdmin))) return;
}

SimulateRequest("/home",              isAdmin: false, num: 1);
SimulateRequest("/admin/dashboard",   isAdmin: false, num: 2);
SimulateRequest("/cached/products",   isAdmin: false, num: 3);
SimulateRequest("/home",              isAdmin: false, num: 4);

// ── SOLUTIONS 4 & 5 — See notes.md for real MVC project instructions ───────────
Console.WriteLine("\n── Exercises 4 & 5: Real MVC Project ──");
Console.WriteLine("Create project: dotnet new mvc -n Day04Exercise");
Console.WriteLine("See notes.md for step-by-step instructions.");
Console.WriteLine("\n✓ All Day 04 exercises complete!");
