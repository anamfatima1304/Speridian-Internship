using System;
using System.Linq;

namespace LINQQueries
{
    internal class LINQUsingQuery
    {
        private readonly BookStoreContext _context;

        public LINQUsingQuery(BookStoreContext context)
        {
            _context = context;
        }

        // Display all books
        public void DisplayAllBooks()
        {
            var result = from book in _context.Books
                         select book;

            foreach (var book in result)
                Console.WriteLine($"{book.BookId} - {book.Title} - {book.Genre} - {book.Price}");
        }

        // Select a single column (e.g., Title)
        public void SelectBookTitles()
        {
            var titles = from book in _context.Books
                         select book.Title;

            foreach (var title in titles)
                Console.WriteLine(title);
        }

        // Choose more than one column
        public void SelectTitleAndPrice()
        {
            var results = from book in _context.Books
                          select new { book.Title, book.Price };

            foreach (var item in results)
                Console.WriteLine($"{item.Title} - {item.Price}");
        }

        // Anonymous class (Title, Author Name, Price)
        public void SelectAnonymousBookInfo()
        {
            var results = from book in _context.Books
            select new
            {
                book.Title,
                book.Price
            };

            foreach (var item in results)
                Console.WriteLine($"{item.Title}  - {item.Price}");
        }
        // Order by Title
        public void OrderByTitle()
        {
            var results = from book in _context.Books
                          orderby book.Title
                          select book;

            foreach (var book in results)
                Console.WriteLine(book.Title);
        }

        // Order by Price descending
        public void OrderByPriceDescending()
        {
            var results = from book in _context.Books
                          orderby book.Price descending
                          select book;

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Order by Genre, then Title
        public void OrderByGenreThenTitle()
        {
            var results = from book in _context.Books
                          orderby book.Genre, book.Title
                          select book;

            foreach (var book in results)
                Console.WriteLine($"{book.Genre} - {book.Title}");
        }

        // Where clause (Price > 150)
        public void WherePriceGreaterThan150()
        {
            var results = from book in _context.Books
                          where book.Price > 150
                          select book;

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Where with && operator (Price > 150 && Genre == "Fiction")
        public void WherePriceAndGenre()
        {
            var results = from book in _context.Books
                          where book.Price > 150 && book.Genre == "Fiction"
                          select book;

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Genre} - {book.Price}");
        }
        // Use First
        public void UseFirst()
        {
            var result = (from book in _context.Books
                          where book.Genre == "Fiction"
                          select book).First();

            Console.WriteLine($"First Fiction Book: {result.Title}");
        }

        // Use FirstOrDefault with default value
        public void UseFirstOrDefault()
        {
            var result = (from book in _context.Books
                          where book.Genre == "Science"
                          select book).FirstOrDefault()
                          ?? new Book { Title = "Default Book", Genre = "Unknown", Price = 0 };

            Console.WriteLine($"First Book: {result.Title} - {result.Genre} - {result.Price}");
        }


        // Use Last
        public void UseLast()
        {
            var result = (from book in _context.Books
                          where book.Genre == "Fiction"
                          select book).ToList().Last(); 

            Console.WriteLine($"Last Fiction Book: {result.Title}");
        }

        // Use LastOrDefault
        public void UseLastOrDefault()
        {
            var result = (from book in _context.Books
                          where book.Genre == "Science"
                          select book).ToList().LastOrDefault();

            Console.WriteLine(result != null
                ? $"Last Science Book: {result.Title}"
                : "No Science Book found.");
        }

        // Use Single
        public void UseSingle()
        {
            var result = (from book in _context.Books
                          where book.BookId == 1
                          select book).Single();

            Console.WriteLine($"Single Book with ID 1: {result.Title}");
        }

        // Use SingleOrDefault
        public void UseSingleOrDefault()
        {
            var result = (from book in _context.Books
                          where book.BookId == 999 
                          select book).SingleOrDefault();

            Console.WriteLine(result != null
                ? $"Book with ID 999: {result.Title}"
                : "No book with ID 999 found.");
        }

        // Use Take
        public void UseTake()
        {
            var result = (from book in _context.Books
                          select book).Take(50);

            foreach (var book in result)
                Console.WriteLine(book.Title);
        }

        // Use Skip
        public void UseSkip()
        {
            var result = (from book in _context.Books
                          select book).Skip(50);

            foreach (var book in result)
                Console.WriteLine(book.Title);
        }

        // Use Distinct on Genres
        public void UseDistinctGenres()
        {
            var result = (from book in _context.Books
                          select book.Genre).Distinct();

            foreach (var genre in result)
                Console.WriteLine(genre);
        }
        // Use All
        public void UseAll()
        {
            var result = (from book in _context.Books
                          select book).All(b => b.Price > 50);

            Console.WriteLine(result ? "All books cost more than 50." : "Some books are 50 or less.");
        }

        // Use Any
        public void UseAny()
        {
            var result = (from book in _context.Books
                          select book).Any(b => b.Genre == "Fiction");

            Console.WriteLine(result ? "There are fiction books." : "No fiction books found.");
        }

        // Use Contains with one array
        public void UseContains()
        {
            int[] array = { 2, 4, 6, 8, 10 };

            bool containsSix = (from num in array select num).Contains(6);
            bool containsNine = (from num in array select num).Contains(9);

            Console.WriteLine(containsSix ? "Array contains 6." : "Array does not contain 6.");
            Console.WriteLine(containsNine ? "Array contains 9." : "Array does not contain 9.");
        }
        // SequenceEqual with integers
        public void SequenceEqualIntegers()
        {
            int[] a1 = { 1, 2, 3 };
            int[] a2 = { 1, 2, 3 };

            var result = (from n in a1 select n).SequenceEqual(a2);
            Console.WriteLine(result ? "Arrays are equal." : "Arrays are not equal.");
        }

        // SequenceEqual using class objects
        public void SequenceEqualBooks()
        {
            var list1 = (from b in _context.Books select b).Take(5).ToList();
            var list2 = (from b in _context.Books select b).Take(5).ToList();

            var result = list1.SequenceEqual(list2);
            Console.WriteLine(result ? "Books are equal (by reference)." : "Books are not equal.");
        }

        // SequenceEqual using comparer class
        public void SequenceEqualWithComparer()
        {
            var list1 = (from b in _context.Books select b).Take(5).ToList();
            var list2 = (from b in _context.Books select b).Take(5).ToList();

            var result = list1.SequenceEqual(list2, new BookIdComparer());
            Console.WriteLine(result ? "Books are equal (by ID)." : "Books are not equal.");
        }

        // Except with integers
        public void ExceptIntegers()
        {
            int[] a1 = { 1, 2, 3, 4 };
            int[] a2 = { 3, 4 };

            var result = (from n in a1 select n).Except(a2);

            Console.WriteLine("Elements in a1 but not in a2:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Except using class objects
        public void ExceptBooks()
        {
            var list1 = (from b in _context.Books select b).Take(10).ToList();
            var list2 = (from b in _context.Books select b).Skip(5).Take(5).ToList();

            var result = list1.Except(list2);
            Console.WriteLine("Books in list1 but not in list2 (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Except using comparer class
        public void ExceptWithComparer()
        {
            var list1 = (from b in _context.Books select b).Take(10).ToList();
            var list2 = (from b in _context.Books select b).Skip(5).Take(5).ToList();

            var result = list1.Except(list2, new BookIdComparer());
            Console.WriteLine("Books in list1 but not in list2 (by ID):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // ExceptBy
        public void ExceptBy()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

            var result = list1.ExceptBy(list2.Select(b => b.BookId), b => b.BookId);
            Console.WriteLine("Books in list1 but not in list2 (ExceptBy BookId):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Intersect with integers
        public void IntersectIntegers()
        {
            int[] a1 = { 1, 2, 3, 4 };
            int[] a2 = { 3, 4, 5 };

            var result = (from n in a1 select n).Intersect(a2);
            Console.WriteLine("Common elements:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Intersect using class objects
        public void IntersectBooks()
        {
            var list1 = (from b in _context.Books select b).Take(10).ToList();
            var list2 = (from b in _context.Books select b).Skip(5).Take(5).ToList();

            var result = list1.Intersect(list2);
            Console.WriteLine("Common books (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Intersect using comparer class
        public void IntersectWithComparer()
        {
            var list1 = (from b in _context.Books select b).Take(10).ToList();
            var list2 = (from b in _context.Books select b).Skip(5).Take(5).ToList();

            var result = list1.Intersect(list2, new BookIdComparer());
            Console.WriteLine("Common books (by ID):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // IntersectBy
        public void IntersectBy()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

            var result = list1.IntersectBy(list2.Select(b => b.BookId), b => b.BookId);
            Console.WriteLine("Common books (IntersectBy BookId):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }
        // Union with integer arrays
        public void UnionIntegers()
        {
            int[] a1 = { 1, 2, 3 };
            int[] a2 = { 3, 4, 5 };

            var result = (from n in a1 select n).Union(a2);

            Console.WriteLine("Union of integers:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Union with comparer class
        public void UnionWithComparer()
        {
            var list1 = (from b in _context.Books select b).Take(5).ToList();
            var list2 = (from b in _context.Books select b).Skip(3).Take(5).ToList();

            var result = list1.Union(list2, new BookIdComparer());

            Console.WriteLine("Union of books (by BookId):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // UnionBy
        public void UnionBy()
        {
            var list1 = _context.Books.Take(5).ToList();
            var list2 = _context.Books.Skip(3).Take(5).ToList();

            var result = list1.UnionBy(list2, b => b.BookId);

            Console.WriteLine("UnionBy of books (by BookId):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Concat with integer arrays
        public void ConcatIntegers()
        {
            int[] a1 = { 1, 2, 3 };
            int[] a2 = { 3, 4, 5 };

            var result = (from n in a1 select n).Concat(a2);

            Console.WriteLine("Concat of integers:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Concat with objects (books)
        public void ConcatBooks()
        {
            var list1 = (from b in _context.Books select b).Take(3).ToList();
            var list2 = (from b in _context.Books select b).Skip(3).Take(3).ToList();

            var result = list1.Concat(list2);

            Console.WriteLine("Concat of books (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Concat with comparer (manual distinct after concat)
        public void ConcatWithComparer()
        {
            var list1 = _context.Books.Take(5).ToList();
            var list2 = _context.Books.Skip(3).Take(5).ToList();

            var result = list1.Concat(list2)
                              .Distinct(new BookIdComparer());

            Console.WriteLine("Concat with comparer (distinct by BookId):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }
        // Inner Join
        public void InnerJoin()
        {
            var result = from book in _context.Books
                         join author in _context.Authors
                         on book.AuthorId equals author.AuthorId
                         select new { book.Title, author.Name };

            Console.WriteLine("Inner Join (Book + Author):");
            foreach (var item in result)
                Console.WriteLine($"{item.Title} - {item.Name}");
        }

        // Two-field Inner Join
        public void TwoFieldJoin()
        {
            var orders = _context.Orders.ToList();
            var books = _context.Books.ToList();

            var result = from order in orders
                         join book in books
                         on new { order.BookId, order.Quantity }
                         equals new { book.BookId, Quantity = 2 } 
                         select new { order.OrderId, book.Title };

            Console.WriteLine("Two-Field Join (BookId & Quantity):");
            foreach (var item in result)
                Console.WriteLine($"OrderId: {item.OrderId} - Book: {item.Title}");
        }

        // Group Join using `into`
        public void GroupJoin()
        {
            var result = from author in _context.Authors
                         join book in _context.Books
                         on author.AuthorId equals book.AuthorId into authorBooks
                         select new
                         {
                             Author = author.Name,
                             Books = authorBooks
                         };

            Console.WriteLine("Group Join (Author + Books):");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Author}:");
                foreach (var book in item.Books)
                    Console.WriteLine($" - {book.Title}");
            }
        }

        // Left Outer Join
        public void LeftOuterJoin()
        {
            var result = from author in _context.Authors
                         join book in _context.Books
                         on author.AuthorId equals book.AuthorId into authorBooks
                         from book in authorBooks.DefaultIfEmpty()
                         select new
                         {
                             Author = author.Name,
                             BookTitle = book != null ? book.Title : "No Book"
                         };

            Console.WriteLine("Left Outer Join (All Authors + Books if any):");
            foreach (var item in result)
                Console.WriteLine($"{item.Author} - {item.BookTitle}");
        }
        // OrderBy and Group
        public void OrderByAndGroup()
        {
            var result = from book in _context.Books.ToList()
                         orderby book.Genre
                         group book by book.Genre into g
                         select g;

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title} - {book.Price}");
            }
        }

        // Order by using key
        public void OrderByUsingGroupKey()
        {
            var result = from book in _context.Books.ToList()
                         group book by book.Genre into g
                         orderby g.Key
                         select g;

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title}");
            }
        }

        // Filtering Grouped Data
        public void FilterGroupedData()
        {
            var result = from book in _context.Books.ToList()
                         group book by book.Genre into g
                         where g.Count() > 5
                         select g;

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title}");
            }
        }

        // Grouped Subquery
        public void GroupedSubQuery()
        {
            var result = from book in _context.Books.ToList()
                         group book by book.Genre into g
                         select new
                         {
                             Genre = g.Key,
                             MaxPrice = g.Max(b => b.Price),
                             Titles = g.Select(b => b.Title)
                         };

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Genre}, Max Price: {group.MaxPrice}");
                foreach (var title in group.Titles)
                    Console.WriteLine($"  {title}");
            }
        }

        // Distinct using group by + FirstOrDefault
        public void DistinctUsingGroupBy()
        {
            var result = from book in _context.Books.ToList()
                         group book by book.Title into g
                         select g.FirstOrDefault();

            foreach (var book in result)
                Console.WriteLine($"{book?.Title} - {book?.Genre}");
        }
        // Count total books
        public void CountBooks()
        {
            var result = (from book in _context.Books.ToList()
                          select book).Count();
            Console.WriteLine($"Total Books: {result}");
        }

        // Max price
        public void MaxBookPrice()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Price).Max();
            Console.WriteLine($"Max Price: {result}");
        }

        // Min price
        public void MinBookPrice()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Price).Min();
            Console.WriteLine($"Min Price: {result}");
        }

        // MaxBy (book with max price)
        public void MaxByBook()
        {
            var result = (from book in _context.Books.ToList()
                          orderby book.Price descending
                          select book).FirstOrDefault();

            Console.WriteLine($"Max Price Book: {result?.Title} - {result?.Price}");
        }

        // MinBy (book with min price)
        public void MinByBook()
        {
            var result = (from book in _context.Books.ToList()
                          orderby book.Price
                          select book).FirstOrDefault();

            Console.WriteLine($"Min Price Book: {result?.Title} - {result?.Price}");
        }

        // Average price
        public void AverageBookPrice()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Price).Average();
            Console.WriteLine($"Average Price: {result}");
        }

        // Sum price
        public void SumBookPrice()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Price).Sum();
            Console.WriteLine($"Total Price: {result}");
        }

        // Sum using aggregation
        public void SumUsingAggregate()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Price).Aggregate((a, b) => a + b);
            Console.WriteLine($"Total Price (Aggregate): {result}");
        }

        // Custom expression in Aggregate
        public void CustomAggregateExpression()
        {
            var result = (from book in _context.Books.ToList()
                          select book.Title).Aggregate((a, b) => a + ", " + b);

            Console.WriteLine($"Book Titles: {result}");
        }

        // Grouping with aggregation
        public void GroupByWithAveragePrice()
        {
            var result = from book in _context.Books.ToList()
                         group book by book.Genre into g
                         select new
                         {
                             Genre = g.Key,
                             AvgPrice = g.Average(b => b.Price)
                         };

            foreach (var item in result)
                Console.WriteLine($"{item.Genre}: {item.AvgPrice:F2}");
        }

        // More efficient: using extension with grouping
        public void GroupByWithCount()
        {
            var result = _context.Books
                .AsEnumerable()
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, Count = g.Count() });
            
            foreach (var item in result)
                Console.WriteLine($"{item.Genre}: {item.Count}");
        }
        // Iterate with foreach using let to transform title
        public void ForEachBookTitle()
        {
            var result = from book in _context.Books
                         let upperTitle = book.Title.ToUpper()
                         select upperTitle;

            foreach (var title in result)
                Console.WriteLine($"Title: {title}");
        }

        // Iterate using foreach and subquery with let for formatting
        public void ForEachAuthorWithBooks()
        {
            var result = from author in _context.Authors
                         let books = (from book in _context.Books
                                      where book.AuthorId == author.AuthorId
                                      let shortTitle = book.Title.Length > 7 ? book.Title.Substring(0, 7) + "..." : book.Title
                                      select shortTitle).ToList()
                         select new
                         {
                             author.Name,
                             Books = books
                         };

            foreach (var author in result)
            {
                Console.WriteLine($"Author: {author.Name}");
                foreach (var bookTitle in author.Books)
                    Console.WriteLine($"  - {bookTitle}");
            }
        }

        // Custom method from foreach using let for extra logic
        public void ForEachWithCustomLogic()
        {
            var result = from book in _context.Books
                         let formatted = $"{book.Title} - {book.Price}"
                         select formatted;

            foreach (var item in result)
                Console.WriteLine($"Book Info: {item}");
        }


    }
}
