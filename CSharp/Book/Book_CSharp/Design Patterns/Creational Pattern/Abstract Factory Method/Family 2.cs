using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class UK_DiscountService : IDiscountService
    {
        public double GetDiscount() => 15.0;
    }

    public class UK_ShippingService : IShippingService
    {
        public double GetShippingCost() => 3.0;
    }
}
