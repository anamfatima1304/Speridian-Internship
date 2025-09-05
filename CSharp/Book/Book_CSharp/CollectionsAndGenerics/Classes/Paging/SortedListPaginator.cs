using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class SortedListPaginator<T> : IPaginated<T>
    {
        //private readonly Lazy<List<T>> _sortedList;
        private readonly int _pageSize;
        private readonly List<T> _sortedList; //for optimized

        public SortedListPaginator(IEnumerable<T> source, int pageSize, IComparer<T> comparer)
        {
            _pageSize = pageSize;
            //_sortedList = new Lazy<List<T>>(() =>
            //{
            //    var list = new List<T>(source);
            //    list.Sort(comparer);
            //    return list;
            //});
            _sortedList = new List<T>(_pageSize);

            foreach (var item in source)
            {
                InsertSorted(item, comparer);  // NEW METHOD CALLED HERE FOR OPTIMIZATION
            }
        }

        private void InsertSorted(T item, IComparer<T> comparer)
        {
            int index = _sortedList.BinarySearch(item, comparer);
            if (index < 0) index = ~index;
            _sortedList.Insert(index, item);

            if (_sortedList.Count > _pageSize)
                _sortedList.RemoveAt(_sortedList.Count - 1); // keep only smallest items
        }

        public int PagesCount =>
            (_sortedList.Count + _pageSize - 1) / _pageSize;

        public IPage<T> this[int index]  // Indexer
        {
            get
            {
                if (index < 0 || index >= PagesCount)
                    throw new IndexOutOfRangeException("Invalid page index");

                return new ProjectingPage<T>(_sortedList, index + 1, _pageSize);
            }
        }

        public IEnumerator<IPage<T>> GetEnumerator()
        {
            for (int i = 0; i < PagesCount; i++)
                yield return this[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
