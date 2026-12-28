namespace MiniLibrary
{
    public class DVD: LibraryItem
    {
        public  int Duration { get; private set; }

        public DVD (string id, string title, int year, int duration) : base(id, title, year)
        {

            Duration = duration;
        }

        public override void ShowInfo()
        {
            string status = IsBorrowed ? "Borrowed" : "Available";
            Console.WriteLine($"[{Id}] DVD {Title}, {Duration} min - {status}");
        }
    }
}