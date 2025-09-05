using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class FullySortedList<T> : IOrderedList<T> // IEnumerable<T>
    {
        private readonly List<T> _items;

        public FullySortedList(IEnumerable<T> items, IComparer<T> comparer)
        {
            _items = new List<T>(items);
            _items.Sort(comparer);
        }

        public T this[int index] => _items[index];

        public int Count => _items.Count;

        public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();

        public IOrderedList<T> GetRange(int start, int count)
        {
            // Return a projection instead of copying the range
            return new Projection<T>(this, start, count);
        }

    }
}
