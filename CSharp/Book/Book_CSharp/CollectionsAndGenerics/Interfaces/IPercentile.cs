using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsAndGenerics
{
    public interface IPercentilesReader<T>
    {
        T GetPercentile(double ratio); // e.g., 0.2 means 20th percentile
    }
}
