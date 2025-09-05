using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns.Structural_Pattern.Bridge
{
    // Abstraction
    public class BookBridge
    {
        private readonly IBookFormatter _formatter;   // Tightly Coupled if _formatter = "";

        public string Title { get; set; }
        public string Author { get; set; }

        public BookBridge(string title, string author, IBookFormatter formatter)
        {
            Title = title;
            Author = author;
            // In this case decoupling
            _formatter = formatter;  // THE BRIDGE
        }

        public void Display() => Console.WriteLine(_formatter.Format(Title, Author));
    }

}
