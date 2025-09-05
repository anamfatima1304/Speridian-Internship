using DependencyInjection.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Classes
{
    public class ImportStatistics : IGetImportStatistics, IWriteImportStatistics
    {
        private int _count = 0;

        public int GetCount()
        {
            return _count;
        }

        public void Increment()
        {
            _count++;
        }
    }

}
