// Updated BookStoreApp.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace ObjectOrientedProgramming
{
    public enum BookType
    {
        Textbook,
        EBook,
        Novel
    }

    public class BookStoreApp
    {
        static List<Book> bookInventory = new List<Book>();
        static List<BookOrder> orders = new List<BookOrder>();
        static BookDataManager dataManager = new BookDataManager();

        public static void Run()
        {
            bookInventory = dataManager.LoadBooks();
            Book.ShowWelcomeMessage();
            bool running = true;

            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n MAIN MENU");
                Console.WriteLine("1. Add New Book");
                Console.WriteLine("2. View All Books");
                Console.WriteLine("3. Apply Discount to a Book");
                Console.WriteLine("4. Create New Book Order");
                Console.WriteLine("5. View Orders");
                Console.WriteLine("6. Save Added Books");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                Console.ResetColor();

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddNewBook();
                        break;
                    case "2":
                        DisplayBooks();
                        break;
                    case "3":
                        ApplyDiscountToBook();
                        break;
                    case "4":
                        CreateBookOrder();
                        break;
                    case "5":
                        DisplayOrders();
                        break;
                    case "6":
                        dataManager.SaveBooks(bookInventory);
                        break;
                    case "7":
                        running = false;
                        Console.WriteLine("Thank you for visiting the Enchanted Bookstore!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void AddNewBook()
        {
            Console.WriteLine("\n ADD A NEW BOOK");
            Console.WriteLine("Select Book Type: 1. Textbook 2. EBook 3. Novel");
            int typeChoice = int.Parse(Console.ReadLine());

            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Author: ");
            string author = Console.ReadLine();

            Console.Write("Enter Pages: ");
            int pages = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double priceValue = double.Parse(Console.ReadLine());

            Console.WriteLine("Choose Currency: 1-USD 2-EUR 3-GBP 4-PKR");
            Currency currency = (Currency)(int.Parse(Console.ReadLine()) - 1);

            Console.Write("Enter Publish Date (yyyy-mm-dd): ");
            DateTime publishDate = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Choose Genre:");
            foreach (var genre in Enum.GetValues(typeof(Genre)))
                Console.WriteLine($"{(int)genre}. {genre}");
            Genre genreChoice = (Genre)Enum.Parse(typeof(Genre), Console.ReadLine());

            Console.Write("Is Available (true/false): ");
            bool isAvailable = bool.Parse(Console.ReadLine());

            Price price = new Price(priceValue, currency);
            Book newBook = null;

            switch ((BookType)(typeChoice - 1))
            {
                case BookType.Textbook:
                    Console.Write("Enter Subject: ");
                    string subject = Console.ReadLine();
                    Console.Write("Enter Educational Level: ");
                    string level = Console.ReadLine();
                    newBook = new Textbook(title, author, pages, price, publishDate, genreChoice, isAvailable, subject, level);
                    break;

                case BookType.EBook:
                    Console.Write("Enter File Size (MB): ");
                    double size = double.Parse(Console.ReadLine());
                    Console.Write("Enter Reader Device Name: ");
                    string deviceName = Console.ReadLine();
                    Device device = new Device(deviceName, "Windows");
                    newBook = new EBook(title, author, pages, price, publishDate, genreChoice, isAvailable, size, device);
                    break;

                case BookType.Novel:
                    Console.Write("Enter Protagonist Name: ");
                    string protagonist = Console.ReadLine();
                    Console.Write("Enter Narrative Style: ");
                    string style = Console.ReadLine();
                    newBook = new Novel(title, author, pages, price, publishDate, genreChoice, isAvailable, protagonist, style);
                    break;
            }

            if (newBook != null)
            {
                bookInventory.Add(newBook);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Book added successfully!");
                Console.ResetColor();
            }
        }

        static void DisplayBooks()
        {
            Console.WriteLine("\n LIST OF BOOKS");

            if (bookInventory.Count == 0)
            {
                Console.WriteLine("No books in inventory.");
                return;
            }

            foreach (var book in bookInventory)
            {
                Console.WriteLine($"\n[ID: {book.Id}]");
                book.DisplayInfo();
            }

            Console.WriteLine($"\n Total Books: {Book.NumberOfBooks}");
        }

        static void ApplyDiscountToBook()
        {
            if (bookInventory.Count == 0)
            {
                Console.WriteLine("No books available to apply discount.");
                return;
            }

            Console.WriteLine("\n APPLY DISCOUNT");

            foreach (var book in bookInventory)
            {
                Console.WriteLine($"ID: {book.Id} - {book.Title} - {book.Price}");
            }

            Console.Write("Enter Book ID: ");
            int bookId = int.Parse(Console.ReadLine());

            Book selectedBook = bookInventory.FirstOrDefault(b => b.Id == bookId);
            if (selectedBook == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.Write("Enter Discount Percentage: ");
            double discount = double.Parse(Console.ReadLine());
            selectedBook.ApplyDiscount(discount);
        }

        static void CreateBookOrder()
        {
            if (bookInventory.Count == 0)
            {
                Console.WriteLine(" No books available to order.");
                return;
            }

            BookOrder order = new BookOrder();
            Console.WriteLine(" Creating a new order...");

            bool addingItems = true;
            while (addingItems)
            {
                Console.WriteLine("\nChoose a book to add:");

                foreach (var book in bookInventory)
                {
                    Console.WriteLine($"ID: {book.Id} - {book.Title}");
                }

                Console.Write("Enter Book ID: ");
                int bookId = int.Parse(Console.ReadLine());

                Book selectedBook = bookInventory.FirstOrDefault(b => b.Id == bookId);
                if (selectedBook == null)
                {
                    Console.WriteLine("Book not found.");
                    continue;
                }

                Console.Write("Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                order.AddItem(selectedBook, quantity);

                Console.Write("Add another book? (yes/no): ");
                addingItems = Console.ReadLine().ToLower() == "yes";
            }

            Console.Write("Mark order as fulfilled? (yes/no): ");
            if (Console.ReadLine().ToLower() == "yes")
            {
                order.FulfillOrder();
            }

            orders.Add(order);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Order placed successfully!");
            Console.ResetColor();
        }

        static void DisplayOrders()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders to display.");
                return;
            }

            Console.WriteLine("\n ALL ORDERS");
            foreach (var order in orders)
                order.DisplayOrder();
        }
    }
}
