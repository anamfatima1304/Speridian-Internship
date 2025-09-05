using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    public class BookService
    {
        private readonly IBookRepository _repository;
        private readonly IBookFormatter _formatter;

        public BookService(IBookRepository repository, IBookFormatter formatter)
        {
            _repository = repository;
            _formatter = formatter;
        }

        public virtual List<string> GetFormattedBooks()
        {
            var books = _repository.GetAllBooks();
            return books.Select(book => _formatter.Format(book)).ToList();
        }
    }

}
