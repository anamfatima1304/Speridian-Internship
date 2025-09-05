using System.Collections.Generic;

namespace LINQQueries
{
    public class BookIdComparer : EqualityComparer<Book>
    {
        public override bool Equals(Book? x, Book? y)
        {
            if (x == null || y == null)
                return false;

            return x.BookId == y.BookId; // Compare by BookId only
        }

        public override int GetHashCode(Book obj)
        {
            return obj.BookId.GetHashCode(); // Unique per book
        }
    }
}
