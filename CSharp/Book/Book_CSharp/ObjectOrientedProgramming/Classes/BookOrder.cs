using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class BookOrder
    {
        public int OrderId { get; }
        public DateTime FulfillmentDate { get; private set; }
        public List<BookOrderItem> OrderItems { get; private set; }
        public bool IsFulfilled { get; private set; }

        public BookOrder()
        {
            OrderId = new Random().Next(1000, 9999);
            OrderItems = new List<BookOrderItem>();
            FulfillmentDate = DateTime.Now.AddSeconds(new Random().Next(10, 60));
            IsFulfilled = false;
        }

        public void AddItem(Book book, int quantity)
        {
            var item = new BookOrderItem(OrderItems.Count + 1, book.Title, book.Author, quantity);
            OrderItems.Add(item);
        }

        public void FulfillOrder()
        {
            IsFulfilled = true;
            FulfillmentDate = DateTime.Now;
        }

        public void DisplayOrder()
        {
            Console.WriteLine($"\n=== Order #{OrderId} ===");
            foreach (var item in OrderItems)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine($"Status: {(IsFulfilled ? "Fulfilled" : "Pending")}");
            Console.WriteLine($"Fulfillment Date: {FulfillmentDate}");
        }
    }

}
