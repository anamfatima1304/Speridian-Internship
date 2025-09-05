using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
    {
    public class ProjectingPage<T> : IPage<T>
    {
        private readonly IReadOnlyList<T> _source;
        public int Ordinal { get; }
        public int PageSize { get; }

        public ProjectingPage(IReadOnlyList<T> source, int ordinal, int pageSize)
        {
            _source = source;
            Ordinal = ordinal;
            PageSize = pageSize;
        }

        public int Count
        {
            get
            {
                int start = (Ordinal - 1) * PageSize;
                int end = Math.Min(start + PageSize, _source.Count);
                return Math.Max(0, end - start);
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            int start = (Ordinal - 1) * PageSize;
            int end = Math.Min(start + PageSize, _source.Count);

            for (int i = start; i < end; i++)
                yield return _source[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
