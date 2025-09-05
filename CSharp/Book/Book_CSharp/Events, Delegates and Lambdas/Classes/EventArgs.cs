using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events__Delegates_and_Lambdas.Classes
{
    public class PagePublishedEventArgs : EventArgs
    {
        public int PageNumber { get; }
        public BookGenre Genre { get; }

        public PagePublishedEventArgs(int pageNumber, BookGenre genre)
        {
            PageNumber = pageNumber;
            Genre = genre;
        }
    }
}

