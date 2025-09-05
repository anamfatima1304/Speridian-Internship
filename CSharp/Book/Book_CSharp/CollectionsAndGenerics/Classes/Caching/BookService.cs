using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{

    // Slow caching User
    public class BookService
    {
        private readonly List<Book> _books;

        public BookService()
        {
            var transparentAuthorCache = new TransparentCache<Author>();

            _books = new List<Book>
        {
            new Book("Dune", transparentAuthorCache.GetOrAdd(new Author("Frank Herbert"))),
            new Book("1984", transparentAuthorCache.GetOrAdd(new Author("George Orwell"))),
            new Book("Sapiens", transparentAuthorCache.GetOrAdd(new Author("Yuval Noah Harari"))),
            new Book("Dune", transparentAuthorCache.GetOrAdd(new Author("Frank Herbert"))) // Duplicate author
        };
        }

        public Book GetBookByTitle(string title)
        {
            Console.WriteLine($"[Service] Fetching {title}...");
            return _books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public List<Book> GetAllBooks() => _books;
    }


}
