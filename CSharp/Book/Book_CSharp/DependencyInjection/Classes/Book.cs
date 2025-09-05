using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection
{ 
    public class Book
    {
        public Book() { }
        public Book(string prefix, string title, string author, double price)
        {
            Title = $"{prefix} {title}";
            Author = author;
            Price = price;
        }
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }

        public void Dispose()
        {
            Console.WriteLine($"Disposing Book: {Title}");
        }
    }
}
