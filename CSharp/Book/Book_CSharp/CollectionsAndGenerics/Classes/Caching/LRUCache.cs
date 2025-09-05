using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class LRUCache<TKey, TValue>
    {
        private readonly int _capacity;
        private readonly Func<TKey, TValue> _fetchStrategy;
        private readonly Dictionary<TKey, LinkedListNode<(TKey, TValue)>> _map = new();
        private readonly LinkedList<(TKey, TValue)> _list = new();

        public LRUCache(int capacity, Func<TKey, TValue> fetchStrategy)
        {
            _capacity = capacity;
            _fetchStrategy = fetchStrategy;
        }

        public TValue Get(TKey key)
        {
            if (_map.TryGetValue(key, out var node))
            {
                _list.Remove(node);
                _list.AddLast(node);
                return node.Value.Item2;
            }

            var value = _fetchStrategy(key);
            var newNode = new LinkedListNode<(TKey, TValue)>((key, value));
            _list.AddLast(newNode);
            _map[key] = newNode;

            if (_map.Count > _capacity)
            {
                var oldest = _list.First;
                if (oldest != null)
                {
                    _map.Remove(oldest.Value.Item1);
                    _list.RemoveFirst();
                }
            }

            return value;
        }
    }
}
