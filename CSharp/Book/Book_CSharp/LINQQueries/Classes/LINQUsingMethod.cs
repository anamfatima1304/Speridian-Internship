using System;
using System.Linq;

namespace LINQQueries
{
    internal class LINQUsingMethod
    {
        private readonly BookStoreContext _context;

        public LINQUsingMethod(BookStoreContext context)
        {
            _context = context;
        }

        // Display all books
        public void DisplayAllBooks()
        {
            var result = _context.Books.ToList();

            foreach (var book in result)
                Console.WriteLine($"{book.BookId} - {book.Title} - {book.Genre} - {book.Price}");
        }

        // Select a single column (e.g., Title)
        public void SelectBookTitles()
        {
            var titles = _context.Books.Select(book => book.Title).ToList();

            foreach (var title in titles)
                Console.WriteLine(title);
        }

        // Choose more than one column
        public void SelectTitleAndPrice()
        {
            var results = _context.Books
                .Select(book => new { book.Title, book.Price })
                .ToList();

            foreach (var item in results)
                Console.WriteLine($"{item.Title} - {item.Price}");
        }

        // Anonymous class (Title, Author Name, Price)
        public void SelectAnonymousBookInfo()
        {
            var results = _context.Books
            .Select(book => new
            {
                book.Title,
                book.Price
            });

            foreach (var item in results)
                Console.WriteLine($"{item.Title} - {item.Price}");
        }
        // Order by Title
        public void OrderByTitle()
        {
            var results = _context.Books
                .OrderBy(book => book.Title)
                .ToList();

            foreach (var book in results)
                Console.WriteLine(book.Title);
        }

        // Order by Price descending
        public void OrderByPriceDescending()
        {
            var results = _context.Books
                .OrderByDescending(book => book.Price)
                .ToList();

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Order by Genre, then Title
        public void OrderByGenreThenTitle()
        {
            var results = _context.Books
                .OrderBy(book => book.Genre)
                .ThenBy(book => book.Title)
                .ToList();

            foreach (var book in results)
                Console.WriteLine($"{book.Genre} - {book.Title}");
        }

        // Where clause (Price > 150)
        public void WherePriceGreaterThan150()
        {
            var results = _context.Books
                .Where(book => book.Price > 150)
                .ToList();

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Where with && operator (Price > 150 && Genre == "Fiction")
        public void WherePriceAndGenre()
        {
            var results = _context.Books
                .Where(book => book.Price > 150 && book.Genre == "Fiction")
                .ToList();

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Genre} - {book.Price}");
        }

        // Use extension method ByGenre
        public void UseExtensionMethod()
        {
            var results = _context.Books
                .ByGenre("Fiction")
                .ToList();

            foreach (var book in results)
                Console.WriteLine($"{book.Title} - {book.Genre}");
        }

        // Use First
        public void UseFirst()
        {
            var result = _context.Books
                .Where(book => book.Genre == "Fiction")
                .First();

            Console.WriteLine($"First Fiction Book: {result.Title}");
        }

        // Use FirstOrDefault
        public void UseFirstOrDefault()
        {
            var result = _context.Books
                .Where(book => book.Genre == "Science")
                .FirstOrDefault();

            Console.WriteLine(result != null
                ? $"First Science Book: {result.Title}"
                : "No Science Book found.");
        }

        // Use Last
        public void UseLast()
        {
            var result = _context.Books
                .Where(book => book.Genre == "Fiction")
                .ToList()
                .Last();

            Console.WriteLine($"Last Fiction Book: {result.Title}");
        }

        // Use LastOrDefault
        public void UseLastOrDefault()
        {
            var result = _context.Books
                .Where(book => book.Genre == "Science")
                .ToList()
                .LastOrDefault();

            Console.WriteLine(result != null
                ? $"Last Science Book: {result.Title}"
                : "No Science Book found.");
        }

        // Use Single
        public void UseSingle()
        {
            var result = _context.Books
                .Where(book => book.BookId == 1)
                .Single();

            Console.WriteLine($"Single Book with ID 1: {result.Title}");
        }

        // Use SingleOrDefault with default value
        public void UseSingleOrDefault()
        {
            var result = _context.Books
                .Where(book => book.BookId == 999)
                .SingleOrDefault()
                ?? new Book { Title = "Not Found", Genre = "None", Price = 0 };

            Console.WriteLine($"Book: {result.Title} - {result.Genre} - {result.Price}");
        }

        // Take first 5 books
        public void UseTake()
        {
            var result = _context.Books.Take(5).ToList();
            foreach (var book in result)
                Console.WriteLine(book.Title);
        }

        // Take books from index 5 to 10 (range using Skip + Take)
        public void UseTakeRange()
        {
            var result = _context.Books.Skip(5).Take(5).ToList();
            foreach (var book in result)
                Console.WriteLine(book.Title);
        }

        // TakeWhile price < 120
        public void UseTakeWhile()
        {
            var result = _context.Books
                .OrderBy(b => b.Price)
                .AsEnumerable()
                .TakeWhile(b => b.Price < 120)
                .ToList();

            foreach (var book in result)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Skip first 10 books
        public void UseSkip()
        {
            var result = _context.Books.Skip(10).ToList();
            foreach (var book in result)
                Console.WriteLine(book.Title);
        }

        // SkipWhile price < 120
        public void UseSkipWhile()
        {
            var result = _context.Books
                .OrderBy(b => b.Price)
                .AsEnumerable()
                .SkipWhile(b => b.Price < 120)
                .ToList();

            foreach (var book in result)
                Console.WriteLine($"{book.Title} - {book.Price}");
        }

        // Distinct genres
        public void UseDistinct()
        {
            var result = _context.Books
                .Select(b => b.Genre)
                .Distinct()
                .ToList();

            foreach (var genre in result)
                Console.WriteLine(genre);
        }

        // DistinctBy author id (returns only one book per author)
        public void UseDistinctBy()
        {
            var result = _context.Books
                .AsEnumerable()
                .DistinctBy(b => b.AuthorId)
                .ToList();

            foreach (var book in result)
                Console.WriteLine($"{book.Title} - Author ID: {book.AuthorId}");
        }

        // Chunk into groups of 10
        public void UseChunk()
        {
            var result = _context.Books
                .ToList()
                .AsEnumerable()
                .Chunk(10);

            int i = 1;
            foreach (var chunk in result)
            {
                Console.WriteLine($"\nChunk {i++}:");
                foreach (var book in chunk)
                    Console.WriteLine(book.Title);
            }
        }
        // Use All
        public void UseAll()
        {
            var result = _context.Books.All(b => b.Price > 50);

            Console.WriteLine(result ? "All books cost more than 50." : "Some books are 50 or less.");
        }

        // Use Any
        public void UseAny()
        {
            var result = _context.Books.Any(b => b.Genre == "Fiction");

            Console.WriteLine(result ? "There are fiction books." : "No fiction books found.");
        }

        // Use Contains with one array
        public void UseContains()
        {
            int[] array = { 2, 4, 6, 8, 10 };

            bool containsSix = array.Contains(6);
            bool containsNine = array.Contains(9);

            Console.WriteLine(containsSix ? "Array contains 6." : "Array does not contain 6.");
            Console.WriteLine(containsNine ? "Array contains 9." : "Array does not contain 9.");
        }

        // Use Contains with custom comparer
        public void UseContainsWithComparer()
        {
            var books = _context.Books.Take(20).ToList();
            var target = new Book { BookId = 15 };

            bool found = books.Contains(target, new BookIdComparer());

            Console.WriteLine(found
                ? "Book with ID 15 was found."
                : "Book with ID 15 was not found.");
        }
        // SequenceEqual with integers
        public void SequenceEqualIntegers()
        {
            int[] a1 = { 1, 2, 3 };
            int[] a2 = { 1, 2, 3 };

            var result = a1.SequenceEqual(a2);
            Console.WriteLine(result ? "Arrays are equal." : "Arrays are not equal.");
        }

        // SequenceEqual with class objects
        public void SequenceEqualBooks()
        {
            var list1 = _context.Books.Take(5).ToList();
            var list2 = _context.Books.Take(5).ToList();

            var result = list1.SequenceEqual(list2);
            Console.WriteLine(result ? "Books are equal (by reference)." : "Books are not equal.");
        }

        // SequenceEqual using comparer
        public void SequenceEqualWithComparer()
        {
            var list1 = _context.Books.Take(5).ToList();
            var list2 = _context.Books.Take(5).ToList();

            var result = list1.SequenceEqual(list2, new BookIdComparer());
            Console.WriteLine(result ? "Books are equal (by ID)." : "Books are not equal.");
        }

        // Except with integers
        public void ExceptIntegers()
        {
            int[] a1 = { 1, 2, 3, 4 };
            int[] a2 = { 3, 4 };

            var result = a1.Except(a2);
            Console.WriteLine("Elements in a1 but not in a2:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Except with class objects
        public void ExceptBooks()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

            var result = list1.Except(list2);
            Console.WriteLine("Books in list1 but not in list2 (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Except with comparer
        public void ExceptWithComparer()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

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

            var result = a1.Intersect(a2);
            Console.WriteLine("Common elements:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Intersect using class objects
        public void IntersectBooks()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

            var result = list1.Intersect(list2);
            Console.WriteLine("Common books (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Intersect using comparer
        public void IntersectWithComparer()
        {
            var list1 = _context.Books.Take(10).ToList();
            var list2 = _context.Books.Skip(5).Take(5).ToList();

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

            var result = a1.Union(a2);

            Console.WriteLine("Union of integers:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Union with comparer class
        public void UnionWithComparer()
        {
            var list1 = _context.Books.Take(5).ToList();
            var list2 = _context.Books.Skip(3).Take(5).ToList();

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

            var result = a1.Concat(a2);

            Console.WriteLine("Concat of integers:");
            foreach (var n in result)
                Console.WriteLine(n);
        }

        // Concat with objects
        public void ConcatBooks()
        {
            var list1 = _context.Books.Take(3).ToList();
            var list2 = _context.Books.Skip(3).Take(3).ToList();

            var result = list1.Concat(list2);

            Console.WriteLine("Concat of books (by reference):");
            foreach (var b in result)
                Console.WriteLine(b.Title);
        }

        // Concat with comparer class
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
            var result = _context.Books
                .Join(_context.Authors,
                      book => book.AuthorId,
                      author => author.AuthorId,
                      (book, author) => new { book.Title, author.Name });

            Console.WriteLine("Inner Join (Book + Author):");
            foreach (var item in result)
                Console.WriteLine($"{item.Title} - {item.Name}");
        }

        // Two-field Inner Join
        public void TwoFieldJoin()
        {
            var orders = _context.Orders.ToList();
            var books = _context.Books.ToList();

            var result = orders
                .Join(books,
                      o => new { o.BookId, o.Quantity },
                      b => new { b.BookId, Quantity = 2 }, // hardcoded for demo
                      (o, b) => new { o.OrderId, b.Title });

            Console.WriteLine("Two-Field Join (BookId & Quantity):");
            foreach (var item in result)
                Console.WriteLine($"OrderId: {item.OrderId} - Book: {item.Title}");
        }

        // Group Join
        public void GroupJoin()
        {
            var result = _context.Authors
                .GroupJoin(_context.Books,
                           author => author.AuthorId,
                           book => book.AuthorId,
                           (author, books) => new { Author = author.Name, Books = books });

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
            var result = _context.Authors
                .GroupJoin(_context.Books,
                           author => author.AuthorId,
                           book => book.AuthorId,
                           (author, books) => new { author, books })
                .SelectMany(a => a.books.DefaultIfEmpty(),
                            (a, book) => new
                            {
                                Author = a.author.Name,
                                BookTitle = book != null ? book.Title : "No Book"
                            });

            Console.WriteLine("Left Outer Join (All Authors + Books if any):");
            foreach (var item in result)
                Console.WriteLine($"{item.Author} - {item.BookTitle}");
        }
        // Order By And Group
        public void OrderByAndGroup()
        {
            var result = _context.Books
                .ToList()
                .OrderBy(b => b.Genre)
                .GroupBy(b => b.Genre);

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title} - {book.Price}");
            }
        }
        // Group By Using key
        public void OrderByUsingGroupKey()
        {
            var result = _context.Books
                .ToList()
                .GroupBy(b => b.Genre)
                .OrderBy(g => g.Key);

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title}");
            }
        }
        // Filter Data in Groups
        public void FilterGroupedData()
        {
            var result = _context.Books
                .ToList()
                .GroupBy(b => b.Genre)
                .Where(g => g.Count() > 5);

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Key}");
                foreach (var book in group)
                    Console.WriteLine($"  {book.Title}");
            }
        }
        // Sub Query in Groups
        public void GroupedSubQuery()
        {
            var result = _context.Books
                .ToList()
                .GroupBy(b => b.Genre)
                .Select(g => new
                {
                    Genre = g.Key,
                    MaxPrice = g.Max(b => b.Price),
                    Titles = g.Select(b => b.Title)
                });

            foreach (var group in result)
            {
                Console.WriteLine($"Genre: {group.Genre}, Max Price: {group.MaxPrice}");
                foreach (var title in group.Titles)
                    Console.WriteLine($"  {title}");
            }
        }
        // Distinct Using Group By
        public void DistinctUsingGroupBy()
        {
            var result = _context.Books
                .ToList()
                .GroupBy(b => b.Title)
                .Select(g => g.FirstOrDefault());

            foreach (var book in result)
                Console.WriteLine($"{book?.Title} - {book?.Genre}");
        }
        // Count total number of books
        public void CountBooks()
        {
            var result = _context.Books.ToList().Count();
            Console.WriteLine($"Total Books: {result}");
        }

        // Get maximum book price
        public void MaxBookPrice()
        {
            var result = _context.Books.ToList().Max(b => b.Price);
            Console.WriteLine($"Max Price: {result}");
        }

        // Get minimum book price
        public void MinBookPrice()
        {
            var result = _context.Books.ToList().Min(b => b.Price);
            Console.WriteLine($"Min Price: {result}");
        }

        // Get the book with the maximum price
        public void MaxByBook()
        {
            var result = _context.Books.ToList().MaxBy(b => b.Price);
            Console.WriteLine($"Max By: {result?.Title} - {result?.Price}");
        }

        // Get the book with the minimum price
        public void MinByBook()
        {
            var result = _context.Books.ToList().MinBy(b => b.Price);
            Console.WriteLine($"Min By: {result?.Title} - {result?.Price}");
        }

        // Get average price of all books
        public void AverageBookPrice()
        {
            var result = _context.Books.ToList().Average(b => b.Price);
            Console.WriteLine($"Average Price: {result}");
        }

        // Get total price using Sum
        public void SumBookPrice()
        {
            var result = _context.Books.ToList().Sum(b => b.Price);
            Console.WriteLine($"Total Price: {result}");
        }

        // Get total price using Aggregate
        public void SumUsingAggregate()
        {
            var result = _context.Books.ToList().Select(b => b.Price).Aggregate((a, b) => a + b);
            Console.WriteLine($"Total Price (Aggregate): {result}");
        }

        // Join all book titles into a single comma-separated string
        public void CustomAggregateExpression()
        {
            var result = _context.Books.ToList().Select(b => b.Title).Aggregate((a, b) => a + ", " + b);
            Console.WriteLine($"All Titles: {result}");
        }

        // Group books by genre and get average price per group
        public void GroupByWithAveragePrice()
        {
            var result = _context.Books
                .ToList()
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, AvgPrice = g.Average(b => b.Price) });

            foreach (var item in result)
                Console.WriteLine($"{item.Genre}: {item.AvgPrice:F2}");
        }

        // Group books by genre and count how many books per genre
        public void GroupByWithCount()
        {
            var result = _context.Books
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, Count = g.Count() });

            foreach (var item in result)
                Console.WriteLine($"{item.Genre}: {item.Count}");
        }
        // Deferred Execution
        public void DemonstrateDeferredExecution()
        {
            Console.WriteLine("Query not yet executed...");

            var query = _context.Books
                                .Where(b => b.Genre == "Fiction")
                                .Select(b => b);

            Console.WriteLine("Query defined. Now starting foreach:");

            //foreach (var book in query)
            //{
            //    Console.WriteLine($"Iterating: {book}");
            //}

            var enumerator = query.GetEnumerator(); 

            while (enumerator.MoveNext())
            {
                var book = enumerator.Current;
                Console.WriteLine($"Iterating: {book}");
            }
        }
        // Demonstrate deferred execution using Where and Take with foreach
        public void DemonstrateWhereTakeWithForeach()
        {
            Console.WriteLine("Query not yet executed...");

            var query = _context.Books.ToList()
                                .Where(b =>
                                {
                                    Console.WriteLine($"Filtering: {b.Title}");
                                    return b.Genre == "Fiction";
                                })
                                .Take(3);

            Console.WriteLine("Query defined. Now starting foreach:");

            foreach (var book in query)
            {
                Console.WriteLine($"Selected: {book.Title}");
            }
        }
        // Non-Streaming Nature (It goes to the whole List First)
        public void UseFilterSimple()
        {
            var books = _context.Books.ToList();

            var result = books.FilterSimple(book => book.Genre == "Fiction");

            Console.WriteLine("Books with genre = Fiction (using FilterSimple):");
            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Genre}");
            }
        }
        
        // Streaming Nature (By using Yield again)
        public void UseFilterSimpleYield()
        {
            var books = _context.Books.ToList();

            var result = books.FilterSimpleYield(book => book.Genre == "Fiction").Take(1);

            Console.WriteLine("Books with genre = Fiction (using FilterSimple):");
            foreach (var book in result)
            {
                Console.WriteLine($"{book.Title} - {book.Genre}");
            }
        }
    }
}
