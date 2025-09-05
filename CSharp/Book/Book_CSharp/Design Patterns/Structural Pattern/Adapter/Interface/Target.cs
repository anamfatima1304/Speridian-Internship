using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Target interface (what client expects)
    public interface INewPrinter
    {
        void PrintDocument(string text);
    }
}
