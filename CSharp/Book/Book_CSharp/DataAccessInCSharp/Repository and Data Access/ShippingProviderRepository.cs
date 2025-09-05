using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class ShippingProviderRepository : Repository<ShippingProvider>
    {
        public ShippingProviderRepository(WareHouseDbContext context) : base(context) { }
    }
}
