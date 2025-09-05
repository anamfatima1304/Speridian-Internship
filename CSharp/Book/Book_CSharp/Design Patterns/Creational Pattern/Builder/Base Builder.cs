using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Base builder
    public class BookBuilder
    {
        private Book _book = new Book();

        public BookBuilder SetTitle(string title)
        {
            _book.Title = title;
            return this;
        }

        public BookBuilder SetAuthor(string author)
        {
            _book.Author = author;
            return this;
        }

        public BookBuilder SetGenre(string genre)
        {
            _book.Genre = genre;
            return this;
        }

        public BookBuilder SetContent(string content)
        {
            _book.Content = content;
            return this;
        }

        public Book Build()
        {
            return _book;
        }
    }

}
