namespace lab4
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");
            Title = title;
            Author = author;
        }

        public virtual string GetInfo() => $"{Title} by {Author}";
    }
}
