namespace MiniLibrary
{
    public abstract class LibraryItem: IBorrowable
    {
        public string Id { get; private set; }
        private string _title;
        private int _year;

        //title validation 
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be empty");

                }
                _title = value;
            }
        }

        //year validaton 
        public int Year
        {
            get { return _year; }
            set
            {
                if(value<1500 || value > 2026)
                {
                    throw new ArgumentException("Year must be between 1500 to 2026");
                }
                _year=value;
            }
        }

        public bool IsBorrowed { get; private set; }

        //contructor
        public LibraryItem(string id, string title, int year)
        {
            Id  = id;
            Title = title;
            Year= year;
            IsBorrowed = false;
        }

        public void Borrow()
        {
            if (IsBorrowed)
            {
                throw new ArgumentException($"{Title} is already borrowed");
            }
            IsBorrowed= true;
        }

        public void Return()
        {
            if (!IsBorrowed)
            {
                throw new ArgumentException($"{Title} isn't borrowed Check the ID number!");
            }
            IsBorrowed = false;
        }

        //show info
        public abstract void ShowInfo();
    }
}