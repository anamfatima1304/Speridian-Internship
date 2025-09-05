using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{ 
    // Decorator
    public abstract class BookDecorator : IBookDeco
    {
        protected IBookDeco _book;

        public BookDecorator(IBookDeco book)
        {
            _book = book;
        }

        public virtual string GetDescription()
        {
            return _book.GetDescription();
        }
    }
}
