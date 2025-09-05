using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public class GridFormatter<T>
    {
        private readonly List<string> _items;

        public GridFormatter(IEnumerable<T> source)
        {
            _items = source.Select(item => item?.ToString() ?? "").ToList();
        }

        public IEnumerable<string> Format(int totalWidth, int gapSize)
        {
            int columns = GetColumnsCount(totalWidth, gapSize);
            var (colWidths, _) = CalculateColumnWidthsAndTotalWidth(columns, gapSize);
            return FormatRows(columns, colWidths, new string(' ', gapSize));
        }

        private int GetColumnsCount(int totalWidth, int gapSize)
        {
            int maxColumns = GetMaxColumnsByFittingFirstRow(totalWidth, gapSize);
            for (int cols = maxColumns; cols >= 1; cols--)
            {
                var (_, width) = CalculateColumnWidthsAndTotalWidth(cols, gapSize, preempt: true, maxWidth: totalWidth);
                if (width <= totalWidth)
                    return cols;
            }

            return 1;
        }

        private int GetMaxColumnsByFittingFirstRow(int totalWidth, int gapSize)
        {
            if (_items.Count == 0)
                return 1;

            int columns = 1;
            int currentWidth = _items[0].Length;

            for (int i = 1; i < _items.Count; i++)
            {
                int nextItemWidth = _items[i].Length;
                int trialWidth = currentWidth + gapSize + nextItemWidth;

                if (trialWidth > totalWidth)
                    break;

                currentWidth = trialWidth;
                columns++;
            }

            return Math.Max(1, columns);
        }

        private (int[] widths, int totalWidth) CalculateColumnWidthsAndTotalWidth(int columns, int gapSize, bool preempt = false, int maxWidth = int.MaxValue)
        {
            int rows = (_items.Count + columns - 1) / columns;
            int[] colWidths = new int[columns];
            int total = 0;

            for (int col = 0; col < columns; col++)
            {
                int max = 0;
                for (int row = 0; row < rows; row++)
                {
                    int index = row * columns + col;
                    if (index < _items.Count)
                        max = Math.Max(max, _items[index].Length);
                }

                colWidths[col] = max;
                total += max;

                if (col > 0)
                    total += gapSize;

                if (preempt && total > maxWidth)
                    return (colWidths, total);
            }

            return (colWidths, total);
        }

        private IEnumerable<string> FormatRows(int columns, int[] colWidths, string gap)
        {
            int rows = (_items.Count + columns - 1) / columns;

            for (int row = 0; row < rows; row++)
            {
                List<string> rowItems = new List<string>();

                for (int col = 0; col < columns; col++)
                {
                    int index = row * columns + col;
                    if (index < _items.Count)
                    {
                        string padded = _items[index].PadRight(colWidths[col]);
                        rowItems.Add(padded);
                    }
                }

                yield return string.Join(gap, rowItems);
            }
        }

        public IEnumerator<string> GetShuffledEnumerator()
        {
            var array = _items.ToArray();
            var rand = new Random();

            for (int i = 0; i < array.Length; i++)
            {
                int j = rand.Next(i, array.Length);
                (array[i], array[j]) = (array[j], array[i]);
            }

            foreach (var item in array)
                yield return item;
        }

    }
}
