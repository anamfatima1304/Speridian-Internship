using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // ConcreteDecorator A
    public class AutographedBook : BookDecorator
    {
        public AutographedBook(IBookDeco book) : base(book) { }

        public override string GetDescription()
        {
            return _book.GetDescription() + " with an author's autograph";
        }
    }

    // ConcreteDecorator B
    public class GiftWrappedBook : BookDecorator
    {
        public GiftWrappedBook(IBookDeco book) : base(book) { }

        public override string GetDescription()
        {
            return _book.GetDescription() + " wrapped as a gift";
        }
    }
}
