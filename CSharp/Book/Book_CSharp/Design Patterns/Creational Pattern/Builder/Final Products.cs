using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Director 1
    public class FictionDirector
    {
        public Book CreateFictionBook()
        {
            return new BookBuilder()
                .SetTitle("The Time Machine")
                .SetAuthor("H.G. Wells")
                .SetGenre("Fiction")
                .SetContent("A journey through time.")
                .Build();
        }
    }

    // Director 2
    public class ScienceDirector
    {
        public Book CreateScienceBook()
        {
            return new BookBuilder()
                .SetTitle("Brief History of Time")
                .SetAuthor("Stephen Hawking")
                .SetGenre("Science")
                .SetContent("About black holes and universe.")
                .Build();
        }
    }
}
