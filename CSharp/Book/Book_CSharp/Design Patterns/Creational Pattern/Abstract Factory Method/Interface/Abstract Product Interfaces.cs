using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public interface IDiscountService
    {
        double GetDiscount();
    }

    public interface IShippingService
    {
        double GetShippingCost();
    }
}
