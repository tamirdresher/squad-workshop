using ReadingList.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var environment = services.GetRequiredService<IHostEnvironment>();
    var path = configuration["Database:Path"] ?? Path.Combine("data", "reading-list.db");
    return new BookStore(Path.GetFullPath(path, environment.ContentRootPath));
});

var app = builder.Build();
app.Services.GetRequiredService<BookStore>().Initialize();

app.MapGet("/api/books", (BookStore store) => Results.Ok(store.List()));

app.MapPost("/api/books", (CreateBook request, BookStore store) =>
{
    var errors = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(request.Title))
        errors["title"] = ["Title is required."];
    if (string.IsNullOrWhiteSpace(request.Author))
        errors["author"] = ["Author is required."];
    if (request.Status is not ("unread" or "read"))
        errors["status"] = ["Status must be unread or read."];

    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var book = store.Add(request.Title!.Trim(), request.Author!.Trim(), request.Status!);
    return Results.Created("/api/books", book);
});

app.Run();

public partial class Program { }
