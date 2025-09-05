using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    public class BookFactory : IBookFactory
    {
        public Book Create(string prefix, string title, string author, double price)
        {
            return new Book(prefix, title, author, price);
        }
    }
}
