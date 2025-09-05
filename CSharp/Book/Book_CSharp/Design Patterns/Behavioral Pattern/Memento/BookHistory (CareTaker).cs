using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookHistory
    {
        private Stack<BookMemento> _history = new Stack<BookMemento>();

        public void Save(BookMemento memento)
        {
            _history.Push(memento);
        }

        public BookMemento Undo()
        {
            return _history.Pop();
        }
    }

}
