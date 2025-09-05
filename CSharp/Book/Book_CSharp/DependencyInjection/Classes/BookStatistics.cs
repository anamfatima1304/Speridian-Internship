using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    using DependencyInjection.Interfaces;
    using System.Text;

    public class BookStatistics : IBookStatistics
    {
        private int _formatted = 0;
        private int _printed = 0;

        public void IncrementFormatted()
        {
            _formatted++;
        }

        public void IncrementPrinted()
        {
            _printed++;
        }

        public string GetStatistics()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Book Statistics ===");
            sb.AppendLine($"Books Formatted: {_formatted}");
            sb.AppendLine($"Books Printed:   {_printed}");
            return sb.ToString();
        }
    }

}
