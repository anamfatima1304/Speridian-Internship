using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    public class BookPurchaseClient
    {
        private readonly IDiscountService _discountService;
        private readonly IShippingService _shippingService;

        public BookPurchaseClient(IBookPurchaseFactory factory)
        {
            _discountService = factory.CreateDiscountService();
            _shippingService = factory.CreateShippingService();
        }

        public void PrintCosts()
        {
            Console.WriteLine($"Discount: {_discountService.GetDiscount()}%");
            Console.WriteLine($"Shipping Cost: ${_shippingService.GetShippingCost()}");
        }
    }
}
