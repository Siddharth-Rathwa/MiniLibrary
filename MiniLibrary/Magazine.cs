namespace MiniLibrary
{
    public class Magazine:LibraryItem
    {
        public int IssueNumber { get; private set; }

        public Magazine(string id, string title, int year, int issuenumber) : base(id, title, year)
        {

            IssueNumber = issuenumber;
        }

        public override void ShowInfo()
        {
            string status = IsBorrowed ? "Borrowed" : "Available";
            Console.WriteLine($"[{Id}]: Magazine {Title} issue no{IssueNumber} ({Year}) - {status}");

        }
    }
}