using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Context
    public class BookStrategy
    {
        public string Title { get; set; }
        public double Price { get; set; }
        private IDiscountStrategy _discountStrategy;

        public BookStrategy(string title, double price)
        {
            Title = title;
            Price = price;
            _discountStrategy = new NoDiscount(); // default
        }

        public void SetDiscountStrategy(IDiscountStrategy strategy)
        {
            _discountStrategy = strategy;
        }

        public double GetFinalPrice()
        {
            return _discountStrategy.ApplyDiscount(Price);
        }
    }
}
