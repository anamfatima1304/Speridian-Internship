using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Concrete Factory for USA
    public class USABookPurchaseFactory : IBookPurchaseFactory
    {
        public IDiscountService CreateDiscountService() => new USA_DiscountService();
        public IShippingService CreateShippingService() => new USA_ShippingService();
    }

    // Concrete Factory for UK
    public class UKBookPurchaseFactory : IBookPurchaseFactory
    {
        public IDiscountService CreateDiscountService() => new UK_DiscountService();
        public IShippingService CreateShippingService() => new UK_ShippingService();
    }
    
}
