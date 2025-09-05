using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class TransparentCache<T> where T : class
    {
        private readonly HashSet<T> _cache = new();

        public T GetOrAdd(T item)
        {
            // Memoization
            if (_cache.TryGetValue(item, out var existing))
                return existing;

            _cache.Add(item);
            return item;
        }

        public IEnumerable<T> GetOrAddAll(IEnumerable<T> items)
        {
            foreach (var item in items)
                yield return GetOrAdd(item);
        }
    }

}
