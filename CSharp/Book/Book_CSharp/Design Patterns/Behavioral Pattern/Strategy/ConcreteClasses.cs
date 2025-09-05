using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Concrete Strategies
    public class NoDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price * 0.9; // 10% off
    }

    public class HolidayDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price * 0.8; // 20% off
    }

}
