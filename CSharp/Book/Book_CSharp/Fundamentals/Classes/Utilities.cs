using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBookWorld
{
    public class Utilities
    {
        private static string directory = @"C:\Users\anam.fatima\Desktop\Speridian Internship\C#\Book\Book_C#\data\";
        private static string fileName = "books.txt";

        // Method that returns the final discounted price
        public static double GetDiscountedPrice(double price, double discount)
        {
            return price - discount;
        }

        // Method that displays book summary (void return type)
        // 0 arguments
        public static void DisplayBookSummary()
        {
            Console.WriteLine("\n--- Book Summary ---");
            Console.WriteLine("Title: Not Provided");
            Console.WriteLine("Author: Not Provided");
            Console.WriteLine("Price: Not Provided");
        }

        // Method Overloading
        public static void DisplayBookSummary(string title)
        {
            Console.WriteLine("\n--- Book Summary ---");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: Unknown");
            Console.WriteLine("Price: Not Available");
        }
        public static void DisplayBookSummary(string title, string author)
        {
            Console.WriteLine("\n--- Book Summary ---");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: Not Available");
        }

        // 3 arguments: title + author + price
        public static void DisplayBookSummary(string title, string author, double price)
        {
            Console.WriteLine("\n--- Book Summary ---");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: $" + price);
        }

        // Calling method with optional parameters
        public static double CalculateReadingTime(int totalPages = 100, double readingSpeed = 50)
        {
            if (readingSpeed <= 0)
            {
                Console.WriteLine("Reading speed must be greater than 0.");
                return 0;
            }

            double hours = totalPages / readingSpeed;
            return hours;
        }

        //  Expression bodied methods
        public static string GreetAuthor(string author) => $"Hi, {author}!";

        // Menu Based Functions
        public static Book CreateBook()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();

            Console.Write("Enter author: ");
            string author = Console.ReadLine();

            Console.Write("Enter number of pages: ");
            int pages = int.Parse(Console.ReadLine());

            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter publish date (yyyy-mm-dd): ");
            DateTime publishDate = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Select Genre:");
            foreach (var g in Enum.GetValues(typeof(Genre)))
                Console.WriteLine($"{(int)g} - {g}");

            Genre genre = (Genre)int.Parse(Console.ReadLine());

            Console.Write("Is the book available? (yes/no): ");
            bool isAvailable = Console.ReadLine().Trim().ToLower() == "yes";

            return new Book(title, author, pages, price, publishDate, genre, isAvailable);
        }

        internal static void CheckForExistingBookFile()
        {
            string path = $"{directory}{fileName}";
            bool existingFileFound = File.Exists(path);
            if (!existingFileFound)
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    Console.ForegroundColor = ConsoleColor.Green; // Set text color
                    Console.WriteLine($"Directory created at: {directory}");
                    Console.ResetColor(); // Reset to default color
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Directory already exists.");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"File already exists at path: {path}");
                Console.ResetColor();
            }
        }
        public static void SaveBooks(List<Book> books)
        {
            string path = $"{directory}{fileName}";

            StringBuilder sb = new StringBuilder();

            foreach (Book book in books)
            {
                sb.Append($"Title: {book.Title}; ");
                sb.Append($"Author: {book.Author}; ");
                sb.Append($"Pages: {book.Pages}; ");
                sb.Append($"Price: {book.Price}; ");
                sb.Append($"Published: {book.PublishDate.ToShortDateString()}; ");
                sb.Append($"Genre: {book.Genre}; ");
                sb.Append($"Available: {book.IsAvailable};");
                sb.Append(Environment.NewLine); // move to next line for each book
            }

            File.WriteAllText(path, sb.ToString());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Books saved successfully!");
            Console.ResetColor();
        }

        public static void LoadBooks(List<Book> books)
        {
            string path = $"{directory}{fileName}";
            if (!File.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No saved file found at path: {path}");
                Console.ResetColor();
            }

            books.Clear();
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    string[] splits = line.Split(';');

                    string title = splits[0].Split(':')[1].Trim();
                    string author = splits[1].Split(':')[1].Trim();
                    int pages = int.Parse(splits[2].Split(':')[1].Trim());
                    double price = double.Parse(splits[3].Split(':')[1].Trim());
                    DateTime publishDate = DateTime.Parse(splits[4].Split(':')[1].Trim());
                    Genre genre = Enum.Parse<Genre>(splits[5].Split(':')[1].Trim());
                    bool isAvailable = bool.Parse(splits[6].Split(':')[1].Trim());

                    Book book = new Book(title, author, pages, price, publishDate, genre, isAvailable);
                    books.Add(book);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"Failed to parse line: {line}");
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Books loaded successfully.");
            Console.ResetColor();
        }


        internal static void LoadBookById(List<Book> books)
        {
            try
            {
                Console.Write("Enter the Book ID (starting from 0): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int bookId))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a numeric ID.");
                    Console.ResetColor();
                    return;
                }

                if (bookId < 0 || bookId >= books.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Book ID is out of range.");
                    Console.ResetColor();
                    return;
                }

                Book selectedBook = books[bookId];

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Book found successfully:");
                Console.ResetColor();
                selectedBook.DisplayInfo();
        }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred while retrieving the book: {ex.Message}");
                Console.ResetColor();
            }
        }

    }
}
