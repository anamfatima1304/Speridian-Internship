using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;

namespace DependencyInjection.Classes
{
    public class BookPrinter
    {
        // Created only when it is called 
        private readonly Lazy<BookService> _bookService;
        private readonly IBookStatistics _stats;

        public BookPrinter(Lazy<BookService> bookService, IBookStatistics stats)
        {
            _bookService = bookService;
            _stats = stats;
        }

        public void PrintBooks()
        {
            var formattedBooks = _bookService.Value.GetFormattedBooks(); // Lazy instantiation
            foreach (var book in formattedBooks)
            {
                Console.WriteLine(book);
                _stats.IncrementPrinted();
            }
        }
    }
}
