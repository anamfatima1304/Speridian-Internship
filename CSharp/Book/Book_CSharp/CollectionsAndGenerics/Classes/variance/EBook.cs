using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class EBook : Book
    {
        public double FileSizeMB { get; set; }

        public EBook(string title, double size) : base(title)
        {
            FileSizeMB = size;
        }

        public override string ToString() => $"EBook: {Title}, {FileSizeMB}MB";
    }

}
