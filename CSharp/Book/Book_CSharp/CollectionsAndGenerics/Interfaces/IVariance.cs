using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    // Covariant interface (out T)
    public interface IOrderedList<out T> : IEnumerable<T>
    {
        T this[int index] { get; }
        int Count { get; }

        // This line is only for Percentile and Outliers
        IOrderedList<T> GetRange(int start, int count);
    }
}
