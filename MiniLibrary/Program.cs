using System.Globalization;
using Microsoft.Extensions.Diagnostics.Tracing;

namespace MiniLibrary;

class Program
{
    static void Main(string[] args)
    {
        List<LibraryItem> items = new List<LibraryItem>();
        items.Add(new Book("1001", "AI Engineer & Data Science", 2019, "Darek Michel"));
        items.Add(new Book("1002", "The power of perseverance", 2015, "Angela Dee"));
        items.Add(new Book("1003", "21 law", 2022, "Maxwell Glean"));
        items.Add(new Magazine("2001", "That's life", 2020, 20201234));
        items.Add(new Magazine("2002", "Take a break", 2025, 2020346));
        items.Add(new DVD("3001", "The pusuit of happines", 2026, 90));
        items.Add(new DVD("3002", "Introduction of programming", 2020, 120));


        bool running = true;
        while (running)
        {
            Console.Clear();
            //menu 
            Console.WriteLine("== LIBRARY MENU ==");
            Console.WriteLine("1. Show all items");
            Console.WriteLine("2. Borrow items");
            Console.WriteLine("3. Return items");
            Console.WriteLine("4. Search by title");
            Console.WriteLine("5. Exit");

            Console.Write("choose an Option: ");
            string userinput = Console.ReadLine();
            int.TryParse(userinput, out int choice);
            bool WaitForEnter = true;
            switch (choice)
            {

                case 1:
                    {
                        Console.Clear();
                        foreach (LibraryItem item in items)
                        {
                            item.ShowInfo();

                        }
                        break;
                    }

                //case 2: Borrow item
                case 2:
                    {

                        Console.Clear();
                        Console.WriteLine("== Borrown an item ==");

                        // show the all item
                        foreach (LibraryItem item in items)
                        {
                            item.ShowInfo();
                        }

                        Console.WriteLine();
                        bool keepAsking = true;
                        while (keepAsking)
                        {
                            //ask the user to get the id
                            Console.Write("please enter the the Id to borrow the book Or press the enter to exit! ");
                            string userborrow = Console.ReadLine().Trim();
                            LibraryItem foundItem = null;
                            if (string.IsNullOrWhiteSpace(userborrow))
                            {
                                keepAsking = false;
                                WaitForEnter = false;
                                break;
                            }

                            //find the item
                            foreach (LibraryItem item in items)
                            {
                                if (item.Id == userborrow)
                                {

                                    foundItem = item;
                                    break;
                                }
                            }
                            if (foundItem == null)
                            {
                                Console.WriteLine("no item's is longer available please check the enter Id!");
                            }
                            else
                            {
                                try
                                {
                                    foundItem.Borrow();
                                    Console.WriteLine($"You borrowed: {foundItem.Title}");
                                    keepAsking = false;


                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine("item's was borrowed!");
                                }
                            }
                        }
                        break;
                    }

                case 3:
                    {
                        Console.Clear();
                        Console.WriteLine("== Return Items ==");

                        bool keepAsking = true;
                        while (keepAsking)
                        {
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID to return (or press enter to go back)");
                            string userReturn = Console.ReadLine().Trim();
                            if (string.IsNullOrWhiteSpace(userReturn))
                            {
                                keepAsking = false;
                                WaitForEnter = false;
                                break;
                            }

                            //create the founditem variable
                            LibraryItem foundReturnitem = null;
                            foreach (LibraryItem item in items)
                            {
                                if (item.Id == userReturn)
                                {
                                    foundReturnitem = item;
                                    break;
                                }
                            }
                            if (foundReturnitem == null)
                            {
                                Console.WriteLine("item is not found to return please check the ID!");
                            }
                            else
                            {
                                try
                                {
                                    foundReturnitem.Return();
                                    Console.WriteLine($"You return {foundReturnitem.Title} successfully ");
                                    keepAsking = false;
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.Message);
                                }
                            }

                        }
                        break;
                    }
                case 4:
                    Console.WriteLine("coming soon");
                    break;

                case 5:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid input!");
                    break;

            }

            if (running && WaitForEnter)
            {
                Console.WriteLine();
                Console.WriteLine("press Enter to goback to the menu!");
                Console.ReadLine();
            }

            Console.WriteLine();
        }
    }
}
