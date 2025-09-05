using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public enum Currency
    {
        USD,
        EUR, 
        GBP,
        PKR
    }

    public class Price
    {
        public double ItemPrice { get; private set; }
        public Currency Currency { get; private set; }

        public Price(double itemPrice, Currency currency)
        {
            ItemPrice = itemPrice >= 0 ? itemPrice : 0;
            Currency = currency;
        }

        // Override ToString for meaningful display
        public override string ToString()
        {
            return $"{ItemPrice} {Currency}";
        }
    }

}
