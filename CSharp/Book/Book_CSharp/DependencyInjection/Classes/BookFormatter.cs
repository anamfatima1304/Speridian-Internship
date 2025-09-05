using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection
{
    public class BookFormatter : IBookFormatter
    {
        private readonly IBookStatistics _stats;

        public BookFormatter(IBookStatistics stats)
        {
            _stats = stats;
        }

        public string Format(Book book)
        {
            _stats.IncrementFormatted();
            return $"{book.Title} by {book.Author} - ${book.Price}";
        }
    }

    // Creating A new version for A/B Testing
    public class NewBookFormatter : IBookFormatter
    {
        public string Format(Book book)
        {
            return $"'{book.Title.ToUpper()}' by {book.Author}, priced at ${book.Price:F2}";
        }
    }
}
