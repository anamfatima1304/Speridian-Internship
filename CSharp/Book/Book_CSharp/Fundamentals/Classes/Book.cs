using Fundamentals.Interfaces;
using Newtonsoft.Json;
using System;

namespace TheBookWorld
{
    // Structure for Publisher
    public struct Publisher
    {
        public string Name;
        public string Country;

        public Publisher(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public void Display()
        {
            Console.WriteLine($"Publisher: {Name}, Country: {Country}");
        }
    }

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

    // Record
    public record BookRecord(string Title, string Author, double Price);

    public class Book : IBook
    {
        // Private fields
        private string _title;
        private string _author;
        private int _pages;
        private double _price;
        private DateTime _publishDate;
        private Genre _genre;
        private bool _isAvailable;

        // Static field
        public static int NumberOfBooks = 0;

        // Public properties (Encapsulation)
        public string Title
        {
            get => _title;
            set => _title = value;
        }

        public string Author
        {
            get => _author;
            set => _author = value;
        }

        public int Pages
        {
            get => _pages;
            private set => _pages = value > 0 ? value : 100;
        }

        public double Price
        {
            get => _price;
            set => _price = value >= 0 ? value : 0;
        }

        public DateTime PublishDate
        {
            get => _publishDate;
            set => _publishDate = value;
        }

        public Genre Genre
        {
            get => _genre;
            set => _genre = value;
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set => _isAvailable = value;
        }

        // Constructor (also uses properties)
        public Book(string title, string author, int pages, double price, DateTime? publishDate, Genre genre, bool isAvailable)
        {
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
        public Book(string title, string author, int pages, double price, DateTime? publishDate, Genre genre)
            : this(title, author, pages, price, publishDate, genre, true) { }

        // Method 1: Full Display
        public void DisplayInfo()
        {
            Console.WriteLine("\n--- Full Book Info ---");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {Pages}");
            Console.WriteLine($"Price: ${Price}");
            Console.WriteLine($"Published: {PublishDate}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Available: {IsAvailable}");
        }

        // Method 2: Short Display
        public void DisplayInfo(string title, string author)
        {
            Console.WriteLine("\n--- Short Book Info ---");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
        }

        // Method 3: Modify value vs reference
        public void ModifyValueAndReference(string title, ref string author)
        {
            title = "New Title";     // Won’t affect original
            author = "New Author";   // Will affect original
        }

        // Method 4: JSON conversion
        public string ConvertToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        // Method 5: Static method
        public static void ShowWelcome()
        {
            Console.WriteLine("Welcome to the Book App!");
        }

        // Method 6: Virtual method
        public virtual void Download()
        {
            
        }
    }

}
