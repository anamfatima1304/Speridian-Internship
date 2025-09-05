using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Adapter class: Adapts OldPrinter to INewPrinter
    public class PrinterAdapter : INewPrinter
    {
        private OldPrinter _oldPrinter;

        public PrinterAdapter(OldPrinter oldPrinter)
        {
            _oldPrinter = oldPrinter;
        }

        public void PrintDocument(string text)
        {
            _oldPrinter.PrintOldWay(text); // Calling to the old method
        }
    }

}
