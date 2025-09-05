using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public static class SortedListFactory
    {

        // This is where <T> has moved to (method level)
        public static FullySortedList<T> Create<T>(IEnumerable<T> items, IComparer<T> comparer)
        {
            return new FullySortedList<T>(items, comparer);
        }
    }
}
