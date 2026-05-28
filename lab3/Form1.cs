namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            Book[] inventory = new Book[]
             {
                new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
                new Magazine { Title = "Tech Monthly", Author = "Jane Doe", IssueNumber = 45 },
                new Ebook { Title = "C# Programming", Author = "John Smith", FileSizeMB = 12.5 },
                new Textbook { Title = "Thomas' Calculus", Author = "George Thomas", Subject = "Mathematics" },
                new AudioBook { Title = "Becoming", Author = "Michelle Obama", Narrator = "Michelle Obama", DurationHours = 19 }
             };


            ProcessBooks(inventory);
        }

        private void ProcessBooks(Book[] books)
        {
            // Task 2 Polymorphism: Display book information in the ListBox
            listBox1.Items.Clear();

            foreach (Book book in books)
            {
                listBox1.Items.Add(book.GetInfo());
            }
        }


        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public virtual string GetInfo()
            {
                return $" {Title} by {Author}";
            }
        }


        public class Magazine : Book
        {
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $" {Title} - Issue: {IssueNumber}";
            }
        }

        public class Ebook : Book
        {
            //Task 2
            public double FileSizeMB { get; set; }

            public override string GetInfo()
            {
                return $"{Title} (Ebook) by {Author} [{FileSizeMB} MB]";
            }
        }

        public class Textbook : Book
        {
            //Task 3
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"{Title} (Textbook) - Subject: {Subject} by {Author}";
            }
        }

        public class AudioBook : Book
        {
            //task 3
            public string Narrator { get; set; }
            public int DurationHours { get; set; }

            public override string GetInfo()
            {
                return $"{Title} (AudioBook) narrated by {Narrator} [Duration: {DurationHours} hrs] - Author: {Author}";
            }
        }

    }
}