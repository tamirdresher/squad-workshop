using Microsoft.Data.Sqlite;

namespace ReadingList.Api;

public sealed record Book(string Id, string Title, string Author, string Status);
public sealed record CreateBook(string? Title, string? Author, string? Status);

public sealed class BookStore(string databasePath)
{
    private readonly string connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath,
        Pooling = false
    }.ToString();

    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS books (
                id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                author TEXT NOT NULL,
                status TEXT NOT NULL CHECK (status IN ('unread', 'read'))
            );
            """;
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<Book> List()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, title, author, status FROM books ORDER BY rowid;";
        using var reader = command.ExecuteReader();
        var books = new List<Book>();
        while (reader.Read())
            books.Add(new Book(reader.GetString(0), reader.GetString(1),
                reader.GetString(2), reader.GetString(3)));
        return books;
    }

    public Book Add(string title, string author, string status)
    {
        var book = new Book(Guid.NewGuid().ToString(), title, author, status);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO books (id, title, author, status)
            VALUES ($id, $title, $author, $status);
            """;
        command.Parameters.AddWithValue("$id", book.Id);
        command.Parameters.AddWithValue("$title", book.Title);
        command.Parameters.AddWithValue("$author", book.Author);
        command.Parameters.AddWithValue("$status", book.Status);
        command.ExecuteNonQuery();
        return book;
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }
}
