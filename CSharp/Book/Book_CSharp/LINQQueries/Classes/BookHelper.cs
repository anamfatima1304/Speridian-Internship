using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQQueries
{
   
    public static class BookHelper
    {
        // 0 references initially
        public static IQueryable<Book> ByGenre(this IQueryable<Book> query, string genre)
        {
            return query.Where(b => b.Genre == genre);
        }

        public static IEnumerable<T> FilterSimple<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            List<T> result = new();

            foreach (var item in source)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public static IEnumerable<T> FilterSimpleYield<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            List<T> result = new();

            foreach (var item in source)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }

        }
    }
}
