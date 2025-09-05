using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns
{
    // Unique state + reference to shared
    public class BookFlyWeight
    {
        public string Title { get; }
        public BookSharedData SharedData { get; }

        public BookFlyWeight(string title, BookSharedData sharedData)
        {
            Title = title;
            SharedData = sharedData;
        }

        public void Display()
        {
            Console.WriteLine($"'{Title}' published by {SharedData.Publisher} in {SharedData.Language}");
        }
    }
}
