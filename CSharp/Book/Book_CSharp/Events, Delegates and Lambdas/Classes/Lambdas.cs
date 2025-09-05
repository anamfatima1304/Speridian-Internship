using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events__Delegates_and_Lambdas.Classes
{
    public class Lambdas
    {
        public static void FilterBooks()
        {
            var books = new List<(string Genre, string Title, int Pages)>
    {
        ("Science", "Physics Basics", 300),
        ("Science", "Advanced Chemistry", 600),
        ("Fiction", "The Lost World", 250),
        ("Biography", "The Einstein Life", 400),
        ("Science", "Quantum Mechanics", 150)
    };

            var sciBooks = books
                .Where(b => b.Genre == "Science" && b.Pages < 500)
                .OrderBy(b => b.Title);

            foreach (var book in sciBooks)
                Console.WriteLine(book.Title);
        }

    }
}
