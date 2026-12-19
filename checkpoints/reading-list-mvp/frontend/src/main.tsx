import { StrictMode, useEffect, useState } from "react";
import type { FormEvent } from "react";
import { createRoot } from "react-dom/client";
import "./styles.css";

type Status = "unread" | "read";
type Book = { id: string; title: string; author: string; status: Status };

async function loadBooks(): Promise<Book[]> {
  const response = await fetch("/api/books");
  if (!response.ok) throw new Error("Could not load books. Check the backend is running.");
  return response.json();
}

function App() {
  const [books, setBooks] = useState<Book[]>([]);
  const [title, setTitle] = useState("");
  const [author, setAuthor] = useState("");
  const [status, setStatus] = useState<Status>("unread");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    let active = true;
    loadBooks()
      .then((result) => { if (active) setBooks(result); })
      .catch((cause: unknown) => {
        if (active) setError(cause instanceof Error ? cause.message : "Could not load books.");
      })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, []);

  async function addBook(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!title.trim() || !author.trim()) {
      setError("Title and author are required.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const response = await fetch("/api/books", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ title, author, status }),
      });
      if (!response.ok) throw new Error("Could not add the book. Check the fields and backend.");
      const created: Book = await response.json();
      setBooks((current) => [...current, created]);
      setTitle("");
      setAuthor("");
      setStatus("unread");
    } catch (cause: unknown) {
      setError(cause instanceof Error ? cause.message : "Could not connect to the backend.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <main>
      <header>
        <p className="eyebrow">YOUR NEXT CHAPTER</p>
        <h1>Reading List</h1>
        <p>A small shelf for the books you want to remember.</p>
      </header>
      <section aria-labelledby="add-heading">
        <h2 id="add-heading">Add a book</h2>
        <form onSubmit={addBook}>
          <label>Title<input required value={title} onChange={(e) => setTitle(e.target.value)} /></label>
          <label>Author<input required value={author} onChange={(e) => setAuthor(e.target.value)} /></label>
          <label>Status
            <select value={status} onChange={(e) => setStatus(e.target.value as Status)}>
              <option value="unread">Unread</option>
              <option value="read">Read</option>
            </select>
          </label>
          <button disabled={saving || loading}>{saving ? "Adding…" : "Add book"}</button>
        </form>
        {error && <p role="alert" className="error">{error}</p>}
      </section>
      <section aria-labelledby="books-heading" aria-busy={loading}>
        <h2 id="books-heading">Your books <span className="count">({books.length})</span></h2>
        {loading ? <p role="status">Loading books…</p> : books.length === 0
          ? <p>No books yet. Add your first one above.</p>
          : <ul>{books.map((book) => (
            <li key={book.id}>
              <div><h3>{book.title}</h3><p>{book.author}</p></div>
              <span className="badge">{book.status === "read" ? "Read" : "Unread"}</span>
            </li>
          ))}</ul>}
      </section>
    </main>
  );
}

createRoot(document.getElementById("root")!).render(<StrictMode><App /></StrictMode>);
