using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Receiver 
    public class BookCommand
    {
        public void Open() => Console.WriteLine("Book opened.");
        public void Close() => Console.WriteLine("Book closed.");
        public void Read() => Console.WriteLine("Reading book...");
    }
}
