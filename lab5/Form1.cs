using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab5
{
    public partial class Form1 : Form
    {
        // ── Entity Models ─────────────────────────────────────────────
        public class Author
        {
            public int AuthorID { get; set; }
            public string Name { get; set; }
            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }
            public virtual Author Author { get; set; }
        }

        // ── Constructor ───────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
        }

        // ── CREATE ────────────────────────────────────────────────────
        void AddBook(string authorName, string bookTitle)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();
            }
        }

        // ── READ ──────────────────────────────────────────────────────
        IEnumerable<string> GetBooksWithAuthors()
        {
            using (var context = new BookstoreContext())
            {
                var booksWithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"[ID: {b.BookID}] {b.Title} by {b.Author.Name}")
                    .ToList();

                return booksWithAuthors;
            }
        }

        // ── UPDATE ────────────────────────────────────────────────────
        private void UpdateBookAndAuthor(int bookId, string newBookTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                               .Include(b => b.Author)
                               .FirstOrDefault(b => b.BookID == bookId);

                if (book == null) { MessageBox.Show("Book not found."); return; }

                book.Title = newBookTitle;
                book.Author.Name = newAuthorName;
                context.SaveChanges();
            }
        }

        // ── DELETE ────────────────────────────────────────────────────

        private bool DeleteBook(int bookId)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books.FirstOrDefault(b => b.BookID == bookId);

                if (book == null) return false;

                context.Books.Remove(book);
                context.SaveChanges();
                return true;
            }
        }

        // ── SEARCH ────────────────────────────────────────────────────
        private IEnumerable<string> SearchBooksByAuthor(string authorName)
        {
            using (var context = new BookstoreContext())
            {
                return context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Author.Name == authorName)
                    .Select(b => $"[ID: {b.BookID}] {b.Title} by {b.Author.Name}")
                    .ToList();
            }
        }

        // ── BUTTON EVENTS ─────────────────────────────────────────────

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text) ||
                string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please fill in both Author Name and Book Title.");
                return;
            }

            AddBook(txtAuthorName.Text, txtBookTitle.Text);
            MessageBox.Show("Book and Author added successfully.");

            txtAuthorName.Clear();
            txtBookTitle.Clear();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();
            listBoxBooks.DataSource = books.ToList();
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int bookId))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }

            // Only check if BOTH are empty, not individually
            // User may want to update just the title or just the author
            string newTitle = txtNewBookTitle.Text.Trim();   // change to your actual name
            string newAuthor = txtNewAuthorName.Text.Trim();  // change to your actual name

            if (string.IsNullOrWhiteSpace(newTitle) && string.IsNullOrWhiteSpace(newAuthor))
            {
                MessageBox.Show("Please enter a new Book Title or Author Name to update.");
                return;
            }

            // If one field is left blank, keep the existing value from DB
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                               .Include(b => b.Author)
                               .FirstOrDefault(b => b.BookID == bookId);

                if (book == null) { MessageBox.Show("Book not found."); return; }

                if (!string.IsNullOrWhiteSpace(newTitle))
                    book.Title = newTitle;

                if (!string.IsNullOrWhiteSpace(newAuthor))
                    book.Author.Name = newAuthor;

                context.SaveChanges();
            }

            MessageBox.Show("Book and Author updated successfully.");
            txtBookID.Clear();
            txtNewAuthorName.Clear();
            txtNewBookTitle.Clear();
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDeleteBookID.Text, out int bookId))
            {
                MessageBox.Show("Please enter a valid Book ID to delete.");
                return;
            }

            bool deleted = DeleteBook(bookId);

            if (deleted)
            {
                MessageBox.Show("Book deleted successfully.");
                txtDeleteBookID.Clear();
            }
            else
            {
                MessageBox.Show("Book not found.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchAuthor.Text))
            {
                MessageBox.Show("Please enter an author name to search.");
                return;
            }

            var results = SearchBooksByAuthor(txtSearchAuthor.Text).ToList();

            if (results.Count == 0)
                MessageBox.Show("No books found for that author.");
            else
                listBoxBooks.DataSource = results;
        }
    }
}