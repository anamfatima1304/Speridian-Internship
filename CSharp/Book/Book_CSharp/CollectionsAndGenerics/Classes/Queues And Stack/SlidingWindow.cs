using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{ 
    public class SlidingWindow<T>
    {
        private readonly Queue<T> _queue = new Queue<T>();
        private readonly TimeSpan _windowSize;
        private readonly Func<T, DateTime> _timeExtractor;

        public SlidingWindow(TimeSpan windowSize, Func<T, DateTime> timeExtractor)
        {
            _windowSize = windowSize;
            _timeExtractor = timeExtractor;
        }

        public void Add(T item)
        {
            _queue.Enqueue(item);
            Cleanup(_timeExtractor(item));
        }

        public void Cleanup(DateTime currentTime)
        {
            while (_queue.Count > 0 && (_timeExtractor(_queue.Peek()) < currentTime - _windowSize))
            {
                _queue.Dequeue();
            }
        }

        public IEnumerable<T> Items => _queue.ToList();

        public int Count => _queue.Count;
        public int TotalPrice(Func<T, int> priceSelector) => _queue.Sum(priceSelector);
        public T MaxPriceItem(Func<T, int> priceSelector) => _queue.OrderByDescending(priceSelector).FirstOrDefault();
    }
}
