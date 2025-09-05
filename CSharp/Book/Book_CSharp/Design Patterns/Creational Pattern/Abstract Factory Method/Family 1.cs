using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class USA_DiscountService : IDiscountService
    {
        public double GetDiscount() => 10.0;
    }

    public class USA_ShippingService : IShippingService
    {
        public double GetShippingCost() => 5.0;
    }

}
