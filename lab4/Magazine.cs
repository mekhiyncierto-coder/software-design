namespace lab4
{
    public class Magazine : Book
    {
        public int IssueNumber { get; set; }

        public Magazine(string title, string author, int issueNumber) : base(title, author)
        {
            if (issueNumber <= 0)
                throw new ArgumentException("Issue number must be positive.");
            IssueNumber = issueNumber;
        }

        public override string GetInfo() => $"{Title} - Issue {IssueNumber}";
    }
}
