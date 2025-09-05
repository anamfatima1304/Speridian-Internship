using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class BookOrderItem
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }

        public BookOrderItem(int id, string bookTitle, string author, int quantity)
        {
            Id = id;
            BookTitle = bookTitle;
            Author = author;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"[Item ID: {Id}] \"{BookTitle}\" by {Author} x {Quantity}";
        }
    }

}
