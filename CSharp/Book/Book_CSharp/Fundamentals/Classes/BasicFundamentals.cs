using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBookWorld
{
    public class BasicFundamentals
    {
        public void ShowBasicSyntax()
        {
            string title = "The C# Journey";
            string author = "John Ohnowa";
            int pages = 350;
            double price = 49.99;
            bool isAvailable = true;
            char genreCode = 't';
            DateTime publishDate = new DateTime(1998, 5, 20);

            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Pages: " + pages);
            Console.WriteLine("Price: $" + price);
            Console.WriteLine("Published: " + publishDate.ToShortDateString());
            Console.WriteLine("In Stock: " + isAvailable);
            Console.WriteLine("Genre Code: " + genreCode);
        }

        public void MathAndCasting()
        {
            int pages = 350;
            double discount = 10.0;
            double price = 49.99;
            double finalPrice = price - discount;
            Console.WriteLine("Price after discount: $" + finalPrice);

            long VeryLongPages = pages;
            int AgainIntLongPages = (int)VeryLongPages;
            Console.WriteLine("Very Long Pages: " + VeryLongPages);

            var NumberOfPagesRead = 30;
            Console.WriteLine("Number of Pages Read: " + NumberOfPagesRead);
        }

        public void ConditionalChecks()
        {
            string author = "John Ohnowa";
            string inputAuthor = "Anam Fatima";
            Console.WriteLine("Author Match: " + (author == inputAuthor));

            DateTime publishDate = new DateTime(1998, 5, 20);
            int pages = 350;
            bool isClassic = publishDate.Year < 2000 && pages > 300;
            Console.WriteLine("Classic Book: " + isClassic);
        }

        public void DataTypeMethods()
        {
            char genreCode = 't';
            Console.WriteLine("Max value of int: " + int.MaxValue);
            Console.WriteLine("Min value of int: " + int.MinValue);
            Console.WriteLine("Is Genre Code a Letter? " + char.IsLetter(genreCode));
            Console.WriteLine("Is Genre Code a Digit? " + char.IsDigit(genreCode));
            Console.WriteLine("Genre Code (uppercase): " + char.ToUpper(genreCode));
        }

        public void DateTimeDemo()
        {
            DateTime now = DateTime.Now;
            Console.WriteLine("Current Date and Time: " + now);
            DateTime futureDate = now.AddDays(5);
            Console.WriteLine("Date After 5 Days: " + futureDate);
            TimeSpan duration = new TimeSpan(2, 30, 0);
            Console.WriteLine("TimeSpan Duration: " + duration);
            DateTime newTime = now.Add(duration);
            Console.WriteLine("Time After Adding TimeSpan: " + newTime);
            Console.WriteLine("Short Date String: " + now.ToShortDateString());
        }

        public void BooleanLogic()
        {
            int pages = 350;
            int readPages = 30;
            bool hasFinishedBook = readPages >= pages;
            bool isHalfway = readPages >= (pages / 2);
            bool isReading = readPages > 0 && readPages < pages;

            Console.WriteLine("Has Finished Book: " + hasFinishedBook);
            Console.WriteLine("Has Read Half or More: " + isHalfway);
            Console.WriteLine("Hasn't Read Yet: " + (readPages == 0));
            Console.WriteLine("Is Currently Reading: " + isReading);
        }

        public void Conditionals()
        {
            int pages = 350;
            Console.Write("Enter the number of pages you read: ");
            int readPages = int.Parse(Console.ReadLine());

            if (readPages == 0)
                Console.WriteLine("You haven't started reading the book.");
            else if (readPages < pages / 2)
                Console.WriteLine("You have just started reading.");
            else if (readPages < pages)
                Console.WriteLine("You're more than halfway through.");
            else
                Console.WriteLine("Congratulations! You've finished the book.");
        }

        public void DateBasedCondition()
        {
            DateTime now = DateTime.Now;
            DateTime publishDate = new DateTime(1998, 5, 20);
            TimeSpan timeSincePublished = now - publishDate;

            if (timeSincePublished.TotalDays < 365)
                Console.WriteLine("This is a new release.");
            else
                Console.WriteLine("This is an old book.");
        }

        public void SwitchExample()
        {
            DateTime publishDate = new DateTime(1998, 5, 20);
            DayOfWeek day = publishDate.DayOfWeek;
            Console.WriteLine("Publish Day: " + day);

            switch (day)
            {
                case DayOfWeek.Monday:
                    Console.WriteLine("Published on Monday — great way to start the week!");
                    break;
                case DayOfWeek.Tuesday:
                    Console.WriteLine("Tuesday release");
                    break;
                case DayOfWeek.Wednesday:
                    Console.WriteLine("Wednesday Master");
                    break;
                case DayOfWeek.Thursday:
                    Console.WriteLine("Thursday release ");
                    break;
                case DayOfWeek.Friday:
                    Console.WriteLine("Friday Artist");
                    break;
                case DayOfWeek.Saturday:
                    Console.WriteLine("Saturday launch");
                    break;
                case DayOfWeek.Sunday:
                    Console.WriteLine("Sunday release ");
                    break;
                default:
                    Console.WriteLine("Unknown publishing day.");
                    break;
            }
        }

        public void Loops()
        {
            int currentPage = 1;
            Console.WriteLine("\nStarting to read the book...");
            while (currentPage <= 5)
            {
                Console.WriteLine("Reading page: " + currentPage);
                currentPage++;
            }
            Console.WriteLine("Stopped reading after page 5.");

            int chapter = 1;
            do
            {
                Console.WriteLine("\nStarting Chapter " + chapter);
                int page = 1;
                while (page <= 2)
                {
                    Console.WriteLine("Reading Chapter " + chapter + ", Page " + page);
                    page++;
                }
                chapter++;
            } while (chapter <= 2);
            Console.WriteLine("\nFinished reading 3 chapters.");

            Console.WriteLine("\nReading pages with continue and break:");
            for (int page = 1; page <= 10; page++)
            {
                if (page == 3)
                {
                    Console.WriteLine("Skipping page " + page);
                    continue;
                }
                if (page == 6)
                {
                    Console.WriteLine("Stopping early at page " + page);
                    break;
                }
                Console.WriteLine("Reading page: " + page);
            }
        }

        public void WorkWithArrays()
        {
            int[] sampleArray = { 1, 2, 3, 4, 5 };
            int[] sampleArray2 = new int[2];

            Console.WriteLine("Original Array:");
            for (int i = 0; i < sampleArray.Length; i++)
            {
                Console.WriteLine($"Array Element {i} : {sampleArray[i]}");
            }

            // CopyTo, Sort, Reverse, Length
            int[] sampleArray3 = new int[5];
            sampleArray.CopyTo(sampleArray3, 0);

            Array.Sort(sampleArray3);
            Console.WriteLine("\nSorted Array:");
            foreach (int item in sampleArray3)
            {
                Console.WriteLine(item);
            }

            Array.Reverse(sampleArray);
            Console.WriteLine("\nReversed Array:");
            foreach (int item in sampleArray)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine($"\nLength of sampleArray: {sampleArray.Length}");
        }
        public void WorkWithCollections()
        {
            // can we store multiple types in collections?
            List<int> numberCollection = new List<int>();

            numberCollection.Add(78);
            numberCollection.Add(54);
            numberCollection.Add(45);
            numberCollection.Add(39);
            numberCollection.Add(67);
            numberCollection.Add(32);

            Console.WriteLine("\nWorking with Collections:");
            Console.WriteLine("Total numbers: " + numberCollection.Count);

            int target = 30;
            if (numberCollection.Contains(target))
            {
                Console.WriteLine($"Yes, the list contains {target}");
            }
            else
            {
                Console.WriteLine($"{target} is not in the list.");
            }

            var CollectionArray = numberCollection.ToArray();
            numberCollection.Clear();
            Console.WriteLine("Collection cleared. Count now: " + numberCollection.Count);
        }

    }
}
