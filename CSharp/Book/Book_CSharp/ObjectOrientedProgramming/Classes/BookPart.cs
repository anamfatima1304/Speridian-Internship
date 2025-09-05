using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public partial class Book
    {
        // Method 1: Full Display
        public virtual void DisplayInfo()
        {
            Console.WriteLine("\n--- Full Book Info ---");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {Pages}");
            Console.WriteLine($"Price: ${Price}");
            Console.WriteLine($"Published: {PublishDate}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Available: {IsAvailable}");
        }

        // Method 2: Short Display (Method Overloading)
        public virtual void DisplayInfo(string title, string author)
        {
            Console.WriteLine("\n--- Short Book Info ---");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
        }

        // Method 3: Modify value vs reference
        public void ModifyValueAndReference(string title, ref string author)
        {
            title = "New Title";     // Won’t affect original
            author = "New Author";   // Will affect original
        }

        // Method 4: Static method

        public static void ShowWelcomeMessage()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
 __        __   _                            _          _   _                 
 \ \      / /__| | ___ ___  _ __ ___   ___  | |_ ___   | |_| |__   ___        
  \ \ /\ / / _ \ |/ __/ _ \| '_ ` _ \ / _ \ | __/ _ \  | __| '_ \ / _ \       
   \ V  V /  __/ | (_| (_) | | | | | |  __/ | || (_) | | |_| | | |  __/       
    \_/\_/ \___|_|\___\___/|_| |_| |_|\___|  \__\___/   \__|_| |_|\___|       
                                                                             
    ╔══════════════════════════════════════════════════════════════╗
    ║                                                              ║
    ║    ?|\/         Enchanted Bookstore         \/|?             ║
    ║                                                              ║
    ║   Explore a world where every page tells a new story...      ║
    ║                                                              ║
    ╚══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
        }


        // Method 6: Virtual method
        public virtual void Download()
        {

        }

        // Method 7: Applying Discount
        public void ApplyDiscount(double discountPercentage)
        {
            if (!_isAvailable)
            {
                Console.WriteLine("This book is currently not available for sale.");
                return;
            }

            if (IsEligibleForDiscount())
            {
                double originalPrice = Price.ItemPrice;
                double discountAmount = originalPrice * (discountPercentage / 100);
                double newPrice = originalPrice - discountAmount;

                // Create a new Price instance to keep immutability in mind
                Price = new Price(newPrice, Price.Currency);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Discount applied! New price: {Price}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Book is not eligible for a discount.");
            }
        }

        // Private helper method
        private bool IsEligibleForDiscount()
        {
            // For example: books older than 2 years can be discounted
            return (DateTime.Now - _publishDate).TotalDays > 730;
        }
    }
}
