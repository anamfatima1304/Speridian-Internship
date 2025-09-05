using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{ 
    // Projection class for GetRange
    public class Projection<T> : IOrderedList<T>
    {
        private readonly IOrderedList<T> _source;
        private readonly int _offset;
        private readonly int _maxCount;

        public Projection(IOrderedList<T> source, int offset, int maxCount)
        {
            _source = source;
            _offset = offset;
            _maxCount = Math.Min(maxCount, _source.Count - offset);
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _maxCount)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _source[_offset + index];
            }
        }

        public int Count => _maxCount;

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
                yield return this[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IOrderedList<T> GetRange(int start, int count)
        {
            return new Projection<T>(_source, _offset + start, count);
        }
    }
}
