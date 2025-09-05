using LINQQueries; // Using Linq DataBase
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsynchronousProgramming.Classes
{
    internal class ParallelLINQ
    {
        private readonly BookStoreContext _context;

        public ParallelLINQ(BookStoreContext context)
        {
            _context = context;
        }
        
        public void DisplayAllBooks()
        {
            var result = (from book in _context.Books
                         select book).AsParallel().AsOrdered().ToList(); ;

            foreach (var book in result)
                Console.WriteLine($"{book.BookId} - {book.Title} - {book.Genre} - {book.Price}");
        }

        public void DisplayAllBooksMethod()
        {
            var result = _context.Books.AsParallel().AsOrdered().ToList();

            foreach (var book in result)
                Console.WriteLine($"{book.BookId} - {book.Title} - {book.Genre} - {book.Price}");
        }

        public void DisplayAllBooksForcedParallelWithCancellation()
        {
            var cts = new CancellationTokenSource();
            cts.CancelAfter(2000); // Cancel after 2 seconds
            CancellationToken token = cts.Token;

            try
            {
                var result = _context.Books
                                     .AsParallel()
                                     .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                                     .WithCancellation(token)
                                     .ToList();

                foreach (var book in result)
                    Console.WriteLine($"{book.BookId} - {book.Title} - {book.Genre} - {book.Price}");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("The parallel query was canceled.");
            }
        }
    }
}
