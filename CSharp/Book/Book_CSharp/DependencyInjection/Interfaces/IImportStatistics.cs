using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Interfaces
{
    public interface IGetImportStatistics
    {
        int GetCount();
    }

    public interface IWriteImportStatistics
    {
        void Increment();
    }

}
