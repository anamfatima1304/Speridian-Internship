using System.Diagnostics;

namespace BookApp
{

    [DebuggerDisplay("Book: {Title}, Pages: {Pages}")]
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Pages { get; set; }

        public Book(int id, string title, int pages)
        {
            Id = id;
            Title = title;
            Pages = pages;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {Id}, Title: {Title}, Pages: {Pages}");
        }
    }
}
