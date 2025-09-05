using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class CoverDesigner
    {
        public void DesignCover() => Console.WriteLine("Designing the book cover...");
    }

    public class Editor
    {
        public void EditContent() => Console.WriteLine("Editing the book content...");
    }

    public class Printer
    {
        public void PrintBook() => Console.WriteLine("Printing the book...");
    }

}
