using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ObjectOrientedProgramming
{
    
    // Enum for Book Genre
    public enum Genre
    {
        Fiction,
        NonFiction,
        Mystery,
        Romance,
        Science,
        Biography,
        Fantasy,
        History,
        SelfHelp
    }

    public partial class Book : System.Object
    {
        // Private fields
        private static int _nextId = 0;
        private string _title;
        private string _author;
        private int _pages;
        private Price _price;
        private DateTime _publishDate;
        private Genre _genre;
        private bool _isAvailable;

        // Static field
        private static int _numberOfBooks = 0;

        public static int NumberOfBooks
        { get { return _numberOfBooks; }
            private set { _numberOfBooks = value; }
        }
        // Public properties (Encapsulation)

        public int Id { get; private set; }
        public string Title
        {
            get => _title;
            private set => _title = value;
        }

        public string Author
        {
            get => _author;
            private set => _author = value;
        }

        public int Pages
        {
            get => _pages;
            private set
            {
                if (value > 0)
                {
                    _pages = value;
                }
                else
                {
                    _pages = 100; // Default to 100 
                }
            }
        }

       public Price Price { get; private set; }


        // Automatic properties
        public DateTime PublishDate
        {
            get; private set;
        }

        public Genre Genre
        {
            get => _genre;
            private set => _genre = value;
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set => _isAvailable = value;
        }

        // Constructor (also uses properties)
        public Book(string title, string author, int pages, Price price, DateTime? publishDate, Genre genre, bool isAvailable)
        {
            Id = ++_nextId; // Assign auto-incremented ID
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            PublishDate = publishDate ?? DateTime.Now;
            Genre = genre;
            IsAvailable = isAvailable;
            NumberOfBooks++;
        }


        // Overloaded constructor
        public Book(string title, string author, int pages, Price price, DateTime? publishDate, Genre genre)
            : this(title, author, pages, price, publishDate, genre, true) { }

    }

}
