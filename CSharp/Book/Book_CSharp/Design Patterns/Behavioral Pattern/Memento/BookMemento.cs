using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookMemento
    {
        public string Title { get; }
        public string Author { get; }

        public BookMemento(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }

}
