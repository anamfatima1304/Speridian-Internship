using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookOriginator
    {
        private Book _book;

        public BookOriginator(Book book)
        {
            _book = book;
        }

        public BookMemento Save()
        {
            return new BookMemento(_book.Title, _book.Author);
        }

        public void Restore(BookMemento memento)
        {
            _book.Title = memento.Title;
            _book.Author = memento.Author;
        }

        public Book GetBook() => _book;
    }

}
