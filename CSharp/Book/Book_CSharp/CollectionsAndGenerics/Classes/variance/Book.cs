using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    // Base class
    public class Book
    {
        public string Title { get; set; }
        public Author Author { get; set; }

        public Book(string title)
        {
            Title = title;
            Author = new Author("Default");
        }

        public Book(string title, Author author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString() => $"{Title} by {Author.Name}";

    }
}
