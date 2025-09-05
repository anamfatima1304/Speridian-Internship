using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public abstract class BookPublisher
    {
        public void PublishBook()
        {
            WriteContent();
            DesignCover();
            Print();
            Market();
        }

        protected abstract void WriteContent();
        protected virtual void DesignCover() => Console.WriteLine("Designing a standard book cover.");
        protected virtual void Print() => Console.WriteLine("Printing book...");
        protected virtual void Market() => Console.WriteLine("Marketing the book...");
    }

}
