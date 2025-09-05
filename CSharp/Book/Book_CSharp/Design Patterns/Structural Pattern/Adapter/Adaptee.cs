using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Existing class with a different interface
    public class OldPrinter
    {
        public void PrintOldWay(string text)
        {
            Console.WriteLine("Old Printer: " + text);
        }
    }
}
