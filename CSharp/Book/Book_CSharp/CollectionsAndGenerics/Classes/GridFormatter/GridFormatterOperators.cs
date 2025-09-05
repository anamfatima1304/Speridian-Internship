using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public static class GridFormatterOperators
    {
        public static IEnumerable<string> ToGrid<T>(this IEnumerable<T> source, int totalWidth, int gap = 2)
        {
            return new GridFormatter<T>(source).Format(totalWidth, gap);
        }

        public static void WriteLines(this IEnumerable<string> lines)
        {
            foreach (var line in lines)
                Console.WriteLine(line);
        }
    }
}
