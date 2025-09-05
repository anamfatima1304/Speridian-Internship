using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // ConcreteComponent
    public class PhysicalBook : IBookDeco
    {
        public string GetDescription()
        {
            return "A physical copy of the book";
        }
    }
}
