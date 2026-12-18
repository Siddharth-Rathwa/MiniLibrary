namespace MiniLibrary
{
    public class Book: LibraryItem
    {
        public string Author { get; private set; }

        public Book(string id, string title, int year, string author) : base(id, title, year) { 
            
            Author = author;
        }

        public override void ShowInfo()
        {
            string status = IsBorrowed ? "Borrowed" : "Available";
            Console.WriteLine($"[{Id}]: Book {Title} by{Author} ({Year}) - {status}");
        }
    }
}