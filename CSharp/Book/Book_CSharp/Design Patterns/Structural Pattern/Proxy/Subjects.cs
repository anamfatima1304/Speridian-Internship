using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class RealBook : IBookProxy
    {
        private string _title;

        public RealBook(string title)
        {
            _title = title;
            LoadFromDisk(_title);
        }

        private void LoadFromDisk(string title)
        {
            Console.WriteLine($"Loading book '{title}' from disk...");
        }

        public void Display()
        {
            Console.WriteLine($"Displaying book: {_title}");
        }
    }

}
