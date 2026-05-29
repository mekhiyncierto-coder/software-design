using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab6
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
        public Form1()
        {
            InitializeComponent();
        }

        // ── Task 1: Async Fetch ───────────────────────────────────────
        public async Task<List<string>> GetBooksAsync()
        {
            using (var context = new BookstoreContext())
            {
                var books = await context.Books
                    .Include(b => b.Author)
                    .Select(b => $"[ID: {b.BookID}] {b.Title} by {b.Author.Name}")
                    .ToListAsync();

                return books;
            }
        }

        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            // Fetch the books asynchronously
            var books = await GetBooksAsync();

            // Display the books in the ListBox
            listBoxBooks.DataSource = books;
        }

        // ── Task 2: Async Save ────────────────────────────────────────
        public async Task SaveBookAsync(string bookTitle, string authorName)
        {
            using (var context = new BookstoreContext())
            {
                // Create new author and book objects
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                // Add the author and book to the context
                context.Authors.Add(author);
                context.Books.Add(book);

                // Save changes asynchronously
                await context.SaveChangesAsync();
            }
        }

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            // Get input values from the TextBoxes
            var authorName = txtAuthorName.Text;
            var bookTitle = txtBookTitle.Text;

            // Save the new book and author asynchronously
            await SaveBookAsync(bookTitle, authorName);

            MessageBox.Show("Book and Author saved successfully.");

            txtAuthorName.Clear();
            txtBookTitle.Clear();
        }

        // ── Task 3: Async Update ──────────────────────────────────────
        public async Task UpdateBookAsync(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = await context.Books
                               .Include(b => b.Author)
                               .FirstOrDefaultAsync(b => b.BookID == bookId);

                if (book == null) { MessageBox.Show("Book not found."); return; }

                if (!string.IsNullOrWhiteSpace(newTitle))
                    book.Title = newTitle;

                if (!string.IsNullOrWhiteSpace(newAuthorName))
                    book.Author.Name = newAuthorName;

                await context.SaveChangesAsync();

            }
        }

        private async void btnUpdateBook_Click(object sender, EventArgs e)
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

        // ── Task 3: Async Delete ──────────────────────────────────────
        public async Task<bool> DeleteBookAsync(int bookId)
        {
            using (var context = new BookstoreContext())
            {
                var book = await context.Books
                               .FirstOrDefaultAsync(b => b.BookID == bookId);

                if (book == null) return false;

                context.Books.Remove(book);
                await context.SaveChangesAsync();
                return true;
            }
        }

        private async void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDeleteBookID.Text, out int bookId))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }

            bool deleted = await DeleteBookAsync(bookId);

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

        // ── Task 3: Progress Bar + Async Fetch ───────────────────────
        private async void btnFetchWithProgress_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;

            var progress = new Progress<int>(value =>
            {
                progressBar1.Value = value;
            });

            var books = await FetchBooksWithProgressAsync(progress);
            listBoxBooks.DataSource = books;

            progressBar1.Value = 100;
        }

        private async Task<List<string>> FetchBooksWithProgressAsync(IProgress<int> progress)
        {
            progress.Report(25);

            using (var context = new BookstoreContext())
            {
                progress.Report(50);

                var books = await context.Books
                    .Include(b => b.Author)
                    .Select(b => $"[ID: {b.BookID}] {b.Title} by {b.Author.Name}")
                    .ToListAsync();

                progress.Report(75);
                return books;
            }
        }

        // ── Task 3: Async Search by Title ─────────────────────────────
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchTitle.Text))
            {
                MessageBox.Show("Please enter a title to search.");
                return;
            }

            using (var context = new BookstoreContext())
            {
                var results = await context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(txtSearchTitle.Text))
                    .Select(b => $"[ID: {b.BookID}] {b.Title} by {b.Author.Name}")
                    .ToListAsync();

                if (results.Count == 0)
                    MessageBox.Show("No books found.");
                else
                    listBoxBooks.DataSource = results;
            }
        }
    }
}