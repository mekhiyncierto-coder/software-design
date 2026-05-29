namespace lab4
{
    public class Ebook : Book
    {
        public int FileSize { get; set; }

        public Ebook(string title, string author, int fileSize) : base(title, author)
        {
            if (fileSize <= 0)
                throw new ArgumentException("File size must be positive.");
            FileSize = fileSize;
        }

        public override string GetInfo() => $"{Title} (Ebook, {FileSize}MB)";
    }
}
