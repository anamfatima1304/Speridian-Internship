using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class BookEntry
    {
        public string Title { get; set; }
        public int Price { get; set; }
        public DateTime TimeAdded { get; set; }

        public BookEntry(string title, int price, DateTime timeAdded)
        {
            Title = title;
            Price = price;
            TimeAdded = timeAdded;
        }

        public override string ToString() => $"[{TimeAdded:HH:mm}] \"{Title}\" - ${Price}";
    }
}
