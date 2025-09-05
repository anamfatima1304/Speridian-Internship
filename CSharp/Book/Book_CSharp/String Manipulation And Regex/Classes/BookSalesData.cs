using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Manipulation_And_Regex.Classes
{
    internal class BookSalesData
    {
        public string Title { get; set; } = String.Empty;
        public long Quantity { get; set; }
        public decimal Price { get; set; }
        public int TaxPercent { get; set; }
        public DateTimeOffset SaleDateTime { get; set; }
        public string IsbnAndEdition { get; set; } = String.Empty;
        public string Category { get; set; } = "";

        public override string ToString()
        {
            return $"Title: {Title}\n" +
                   $"Quantity Sold: {Quantity}\n" +
                   $"Price: {Price:C}\n" +
                   $"Tax: {TaxPercent}%\n" +
                   $"Sale Date & Time: {SaleDateTime:yyyy-MM-dd hh:mm tt}\n" +
                   $"ISBN & Edition: {IsbnAndEdition}\n" +
                   $"Category: {Category}\n" +
                   $"------------------------------------------";
        }
    }
}
