using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics.Classes.Queues_And_Stack
{
    public class MonotonicQueue
    {
        private LinkedList<BookEntry> deque = new();

        public void Push(BookEntry book)
        {
            while (deque.Count > 0 && deque.Last.Value.Price < book.Price)
                deque.RemoveLast();
            deque.AddLast(book);
        }

        public void Pop(BookEntry book)
        {
            if (deque.Count > 0 && deque.First.Value == book)
                deque.RemoveFirst();
        }

        public BookEntry Max() => deque.First.Value;
    }
}
