using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using ReadingList.Api;
using Xunit;

namespace ReadingList.Api.Tests;

public sealed class BooksTests : IDisposable
{
    private readonly string directory = Path.Combine(AppContext.BaseDirectory,
        "data", Guid.NewGuid().ToString());

    private ApiFactory CreateApp() => new(Path.Combine(directory, "books.db"));

    [Fact]
    public async Task EmptyListIsAnArray()
    {
        using var app = CreateApp();
        using var client = app.CreateClient();
        var response = await client.GetAsync("/api/books");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await response.Content.ReadFromJsonAsync<Book[]>())!);
    }

    [Theory]
    [InlineData("unread")]
    [InlineData("read")]
    public async Task AddedBookIsReturnedAndListed(string status)
    {
        using var app = CreateApp();
        using var client = app.CreateClient();
        var response = await client.PostAsJsonAsync("/api/books",
            new { title = "  The Left Hand of Darkness  ", author = " Ursula K. Le Guin ", status });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(created);
        Assert.True(Guid.TryParse(created.Id, out _));
        Assert.Equal("The Left Hand of Darkness", created.Title);
        Assert.Equal("Ursula K. Le Guin", created.Author);
        Assert.Equal(status, created.Status);
        var books = await client.GetFromJsonAsync<Book[]>("/api/books");
        Assert.Equal(created, Assert.Single(books!));
    }

    [Theory]
    [InlineData(null, "Author", "unread", "title")]
    [InlineData("", "Author", "unread", "title")]
    [InlineData("   ", "Author", "unread", "title")]
    [InlineData("Title", null, "unread", "author")]
    [InlineData("Title", "", "unread", "author")]
    [InlineData("Title", "\t", "unread", "author")]
    [InlineData("Title", "Author", null, "status")]
    [InlineData("Title", "Author", "", "status")]
    [InlineData("Title", "Author", "reading", "status")]
    [InlineData("Title", "Author", "READ", "status")]
    public async Task InvalidInputReturns400WithoutSaving(
        string? title, string? author, string? status, string field)
    {
        using var app = CreateApp();
        using var client = app.CreateClient();
        var response = await client.PostAsJsonAsync("/api/books", new { title, author, status });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>();
        Assert.Contains(field, problem!.Errors.Keys);
        Assert.Empty((await client.GetFromJsonAsync<Book[]>("/api/books"))!);
    }

    [Fact]
    public async Task BookSurvivesANewAppInstance()
    {
        Book? created;
        using (var app = CreateApp())
        using (var client = app.CreateClient())
        {
            var response = await client.PostAsJsonAsync("/api/books",
                new { title = "Dune", author = "Frank Herbert", status = "read" });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            created = await response.Content.ReadFromJsonAsync<Book>();
        }

        using var restartedApp = CreateApp();
        using var restartedClient = restartedApp.CreateClient();
        var books = await restartedClient.GetFromJsonAsync<Book[]>("/api/books");
        Assert.Equal(created, Assert.Single(books!));
    }

    public void Dispose()
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }

    private sealed record ValidationProblem(Dictionary<string, string[]> Errors);

    private sealed class ApiFactory(string databasePath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Database:Path"] = databasePath
                }));
    }
}
