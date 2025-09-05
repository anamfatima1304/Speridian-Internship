using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Shared state (Flyweight)
    public class BookSharedData
    {
        public string Publisher { get; }
        public string Language { get; }

        public BookSharedData(string publisher, string language)
        {
            Publisher = publisher;
            Language = language;
        }
    }
}
