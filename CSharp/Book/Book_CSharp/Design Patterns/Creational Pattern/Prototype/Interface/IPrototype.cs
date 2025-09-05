using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Prototype Interface
    public interface IBookPrototype
    {
        BookPrototype ShallowCopy();
        BookPrototype DeepCopy();
    }

}
