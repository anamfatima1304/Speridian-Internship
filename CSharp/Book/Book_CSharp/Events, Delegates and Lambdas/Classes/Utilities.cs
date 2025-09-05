using System;

namespace Events__Delegates_and_Lambdas.Classes
{
    public enum BookGenre
    {
        Fiction,
        Science,
        Biography
    }

    public static class Utilities
    {
        public static void NotifyInventorySystem(int pages, BookGenre genre)
        {
            Console.WriteLine($"[Inventory] Added book with {pages} pages under {genre} genre.");
        }

        public static void NotifyAuthor(int pages, BookGenre genre)
        {
            Console.WriteLine($"[Author] Congratulations! Your {genre} book with {pages} pages is published.");
        }

        public static void BookEvents_BookPublished(object sender, PagePublishedEventArgs e)
        {
            Console.WriteLine($"[Event Handler] Page {e.PageNumber} of {e.Genre} book has been published.");
        }

        public static void BookEvents_WorkCompleted(object sender, EventArgs e)
        {
            Console.WriteLine($"[Event Handler] Book has been published completely.");
        }

        public static void ProcessAction(int a, int b, Action<int, int> action)
        {
            Console.WriteLine("Performing the Action");
            action(a, b);
        }

        public static int ProcessFunc(int a, int b, Func<int, int, int> func)
        {
            Console.WriteLine("Performing the Func");
            return func(a, b);
        }

    }
}