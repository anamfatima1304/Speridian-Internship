using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class OrderedPercentilesReader<T> : IPercentilesReader<T>
    {
        private readonly IOrderedList<T> _list;

        public OrderedPercentilesReader(IOrderedList<T> list)
        {
            _list = list;
        }

        public T GetPercentile(double ratio)
        {
            if (ratio < 0 || ratio >= 1)
                throw new ArgumentOutOfRangeException(nameof(ratio));

            int index = (int)(_list.Count * ratio);
            index = Math.Min(Math.Max(index, 0), _list.Count - 1); // index
            return _list[index];
        }
    }
}
