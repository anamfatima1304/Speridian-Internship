using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public static class BookFactory
    {
        public static IBook CreateBook(string type)
        {
            return type switch
            {
                "fiction" => new FictionBook(),
                "nonfiction" => new NonFictionBook(),
                _ => throw new ArgumentException("Unknown book type")
            };
        }
    }
}
