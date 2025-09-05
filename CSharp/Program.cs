using System;

namespace BookDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Primitive data types and DateTime
            string title = "The C# Journey";
            string author = "Anam Fatima";
            int pages = 350;
            double price = 49.99;
            bool isAvailable = true;
            char genreCode = 'T';
            DateTime publishDate = new DateTime(1998, 5, 20);

            // Display data
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Pages: " + pages);
            Console.WriteLine("Price: $" + price);
            Console.WriteLine("Published: " + publishDate.ToShortDateString());
            Console.WriteLine("In Stock: " + isAvailable);
            Console.WriteLine("Genre Code: " + genreCode);

            // Use of arithmetic and logical operators
            double discount = 10.0;
            double finalPrice = price - discount;
            Console.WriteLine("Price after discount: $" + finalPrice);

            string inputAuthor = "Anam Fatima";
            Console.WriteLine("Author Match: " + (author == inputAuthor));

            bool isClassic = publishDate.Year < 2000 && pages > 300;
            Console.WriteLine("Classic Book: " + isClassic);

            // int methods
            Console.WriteLine("Max value of int: " + int.MaxValue);
            Console.WriteLine("Min value of int: " + int.MinValue);

            // char methods
            Console.WriteLine("Is Genre Code a Letter? " + char.IsLetter(genreCode));
            Console.WriteLine("Is Genre Code a Digit? " + char.IsDigit(genreCode));
            Console.WriteLine("Genre Code (uppercase): " + char.ToUpper(genreCode));

        }
    }
}