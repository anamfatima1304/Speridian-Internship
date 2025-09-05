using DependencyInjection.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection
{
    public class BookRepository : IBookRepository
    {
        private readonly string _storagePath;

        public BookRepository(IOptions<BookRepositoryOptions> options)
        {
            _storagePath = options.Value.StoragePath;
        }
        public List<Book> GetAllBooks()
        {
            return new List<Book>
        {
            new Book { Title = "1984", Author = "George Orwell", Price = 9.99 },
            new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Price = 14.99 }
        };
        }
    }

}
