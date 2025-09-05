using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Product
    public class Book
    {
        public string Title;
        public string Author;
        public string Genre;
        public string Content;

        public override string ToString()
        {
            return $"{Title} by {Author} ({Genre}) - {Content}";
        }
    }
}
