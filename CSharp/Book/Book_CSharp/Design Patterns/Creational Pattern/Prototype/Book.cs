using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookPrototype : IBookPrototype
    {
        public string Title { get; set; }                   // Value type (string is immutable)
        public List<string> Chapters { get; set; }          // Reference type
        public BookPrototype ShallowCopy()
        {
            return (BookPrototype)this.MemberwiseClone(); // shallow copy
        }

        public BookPrototype DeepCopy()
        {
            //return new BookPrototype
            //{
            //    Title = this.Title,
            //    Chapters = new List<string>(this.Chapters)  // New list = deep copy of reference type
            //};

            string json = JsonSerializer.Serialize(this);
            BookPrototype copy = JsonSerializer.Deserialize<BookPrototype>(json);
            return copy;
        }
    }
}
