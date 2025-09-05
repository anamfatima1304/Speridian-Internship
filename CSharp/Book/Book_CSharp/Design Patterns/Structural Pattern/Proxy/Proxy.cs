using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookProxy : IBookProxy
    {
        private RealBook _realBook;
        private string _title;

        public BookProxy(string title)
        {
            _title = title;
        }

        public void Display()
        {
            if (_realBook == null)
            {
                _realBook = new RealBook(_title); // expensive creation
            }

            _realBook.Display();
        }
    }

}
