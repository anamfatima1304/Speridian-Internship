using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace BookApp
{
    public class BookManager
    {
        private List<Book> books = new List<Book>();
        private readonly ILogger<BookManager> _logger;

        public BookManager(ILogger<BookManager> logger)  // ILogger<BookManager> logger
        {
            _logger = logger;
            books.Add(new Book(1, "Demo 1", 100));
            books.Add(new Book(2, "Demo 1", 200));
            books.Add(new Book(3, "Demo 1", 300));
            _logger.LogInformation("Initialized BookManager with 3 demo books.");
        }

        public void AddBook()
        {
            try
            {
                Console.Write("Enter ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Title: ");
                string title = Console.ReadLine();

                Console.Write("Enter Pages: ");
                int pages = Convert.ToInt32(Console.ReadLine());

                books.Add(new Book(id, title, pages));
                _logger.LogInformation("Book added: ID={Id}, Title={Title}, Pages={Pages}", id, title, pages);
                if (pages > 500)
                {
                    _logger.LogWarning("Book with ID {Id} has {Pages} pages. Consider splitting it.", id, pages);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book.");
            }
        }

        [DebuggerHidden]
        public void ViewBooks()
        {
            _logger.LogInformation("Displaying all books...");
            foreach (var book in books)
                book.Display();
        }

        public void ShowTotalPages()
        {
            int total = 0;
            for (int i = 1; i < books.Count; i++) // Intentional bug (i = 1)
            {
                //if (Debugger.IsAttached)
                //{
                //    Debugger.Break(); // Used Politely
                //}
                Debug.WriteLine($"Processing Book ID: {books[i].Id}, Pages: {books[i].Pages}, Title: {books[i].Title}");

                total += books[i].Pages;

                Debug.WriteLine($"Running Total: {total}");
            }
            _logger.LogInformation("Total pages across all books: {Total}", total);
            Console.WriteLine("Total Pages: " + total);
        }
    }
}
