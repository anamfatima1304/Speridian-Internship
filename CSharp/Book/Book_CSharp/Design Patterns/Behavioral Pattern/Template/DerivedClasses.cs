using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class NovelPublisher : BookPublisher
    {
        protected override void WriteContent() => Console.WriteLine("Writing fictional novel content.");
    }

    public class TextbookPublisher : BookPublisher
    {
        protected override void WriteContent() => Console.WriteLine("Writing educational textbook content.");
        protected override void Market() => Console.WriteLine("Marketing to schools and universities.");
    }
}
