using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class SimpleFormatter : IBookFormatter
    {
        public string Format(string title, string author) => $"{title} by {author}";
    }

    public class FancyFormatter : IBookFormatter
    {
        public string Format(string title, string author) => $"*{title}* --- [{author}]";
    }
}
