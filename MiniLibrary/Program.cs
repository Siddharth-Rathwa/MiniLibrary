namespace MiniLibrary;

class Program
{
    static void Main(string[] args)
    {
        List<LibraryItem> items=new List<LibraryItem>();
        items.Add(new Book("1001", "AI Engineer & Data Science", 2019, "Darek Michel"));
        items.Add(new Book("1002", "The power of perseverance", 2015, "Angela Dee"));
        items.Add(new Book("1003", "21 law", 2022, "Maxwell Glean"));
        items.Add(new Magazine("2001", "That's life", 2020, 20201234));
        items.Add(new Magazine("2002", "Take a break", 2025, 2020346));
        items.Add(new DVD("3001", "The pusuit of happines", 2026, 90));
        items.Add(new DVD("3002", "Introduction of programming", 2020, 120));

        

        foreach(LibraryItem item in items)
        {
            item.ShowInfo();
            
        }
    }
}
