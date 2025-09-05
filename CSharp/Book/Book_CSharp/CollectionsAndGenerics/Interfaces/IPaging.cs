using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public interface IPaginated<T> : IEnumerable<IPage<T>>
    {
        int PagesCount { get; }
        IPage<T> this[int pageIndex] { get; }
    }

    public interface IPage<T> : IEnumerable<T>
    {
        int Ordinal { get; }
        int Count { get; }
        int PageSize { get; }
    }

}
