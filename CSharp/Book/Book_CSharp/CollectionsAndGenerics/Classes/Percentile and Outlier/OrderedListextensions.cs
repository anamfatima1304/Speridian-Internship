using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public static class OrderedListExtensions
    {
        public static IOrderedList<T> RemoveOutliers<T>(this IOrderedList<T> list, double percent)
        {
            int countToRemove = (int)(list.Count * percent / 2.0);
            return list.GetRange(countToRemove, list.Count - 2 * countToRemove);
        }
    }
}
