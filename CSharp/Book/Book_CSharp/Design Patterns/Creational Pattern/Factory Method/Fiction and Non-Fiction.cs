using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class FictionBook : IBook
    {
        public void PrintDetails() => Console.WriteLine("This is a Fiction Book.");
    }

    public class NonFictionBook : IBook
    {
        public void PrintDetails() => Console.WriteLine("This is a Non-Fiction Book.");
    }
}
