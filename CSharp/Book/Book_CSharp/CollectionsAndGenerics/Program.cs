using CollectionsAndGenerics;
using CollectionsAndGenerics.Classes.Queues_And_Stack;
using System;
using System.Collections.Immutable;
class Program
{
    static void Main()
    {
        var data = new List<string> { "apple", "banana", "grape", "mango", "kiwi", "peach", "blueberry", "orange", "fig", "date" };

        //var formatter = data.ToGrid(totalWidth: 35, gap: 3);
        //formatter.WriteLines();

        #region Shuffling ALgorithm
        //var formatter2 = new GridFormatter<string>(data);
        //var shuffledEnumerator = formatter2.GetShuffledEnumerator();

        //// Step 4: Use the enumerator to read items
        //Console.WriteLine("Shuffled Names:");
        //while (shuffledEnumerator.MoveNext())
        //{
        //    Console.WriteLine(shuffledEnumerator.Current);
        //}
        #endregion

        #region Pagination
        //// Amortized Performance (First page takes all the cost)
        //var paginator = new SortedListPaginator<string>(
        //    data,
        //    pageSize: 3,
        //    comparer: StringComparer.OrdinalIgnoreCase
        //);

        //// Display paginated output
        //foreach (var page in paginator)
        //{
        //    Console.WriteLine($"Page {page.Ordinal} (Count: {page.Count}):");
        //    foreach (var item in page)
        //    {
        //        Console.WriteLine($"{item}");
        //    }
        //    Console.WriteLine();
        //}
        #endregion

        #region Improved pagination (Partially Sorted Array)
        //int pageSize = 5;

        //var comparer = StringComparer.Ordinal; // sort alphabetically
        //var paginator = new SortedListPaginator<string>(data, pageSize, comparer);

        //var firstPage = paginator[0];

        //Console.WriteLine("=== First Page (Top 5 Alphabetically) ===");
        //foreach (var item in firstPage)
        //{
        //    Console.WriteLine(item);
        //}

        #endregion

        #region Variance
        //List<EBook> ebooks = new List<EBook>
        //    {
        //        new EBook("AI", 1.2),
        //        new EBook("C# Mastery", 3.5)
        //    };

        //// Covariant usage with IEnumerable<Book>
        //foreach (var book in ebooks)
        //    Console.WriteLine(book);


        //var orderedBooks = new OrderedBookList(new List<Book>
        //    {
        //        new Book("Algorithms"),
        //        new EBook("Deep Learning", 2.0)
        //    });

        //Console.WriteLine("\nOrderedBookList:");
        //for (int i = 0; i < orderedBooks.Count; i++)
        //    Console.WriteLine(orderedBooks[i]);

        //// Contravariant IComparer<Book>
        //var allBooks = new List<EBook>
        //    {
        //        new EBook("Zebra", 1.1),
        //        new EBook("Apple", 2.5),
        //        new EBook("Monkey", 1.3)
        //    };

        //// BookComparer can be used for EBooks because IComparer<T> is contravariant
        //allBooks.Sort(new BookComparer());

        //Console.WriteLine("\nSorted EBooks with BookComparer:");
        //foreach (var book in allBooks)
        //    Console.WriteLine(book);
        #endregion

        #region Generic Inference
        //var books = new List<Book>
        //{
        //    new Book("Zebra Algorithms"),
        //    new Book("C# Basics"),
        //    new Book("Artificial Intelligence")
        //};
        //var sortedBooks = SortedListFactory.Create(books, new BookComparer());

        //foreach (var book in sortedBooks)
        //    Console.WriteLine(book);
        #endregion

        #region Dictionaries and Hash Set
        //var authorPool = new HashSet<Author>();

        //// Reuse author from pool
        //Author GetSharedAuthor(string name)
        //{
        //    var newAuthor = new Author(name); // still creates a new object but don't allocate
        //    if (authorPool.TryGetValue(newAuthor, out var existing))
        //        return existing;

        //    authorPool.Add(newAuthor);
        //    return newAuthor;
        //}

        //Dictionaries reusing same author
        //var books = new List<Book>
        //{
        //    new Book("Clean Code", GetSharedAuthor("Sara")),
        //    new Book("AI for Kids", GetSharedAuthor("Anam")),
        //    new Book("Deep Learning", GetSharedAuthor("Ali")),
        //    new Book("Data Structures", GetSharedAuthor("Ali")),
        //    new Book("Algorithms Unlocked", GetSharedAuthor("Anam"))
        //};

        //// Dictionary: group books by author (no order)
        //var dict = new Dictionary<Author, List<Book>>();
        //foreach (var book in books)
        //{
        //    if (!dict.ContainsKey(book.Author))
        //        dict[book.Author] = new List<Book>();
        //    dict[book.Author].Add(book);
        //}

        //Console.WriteLine("Dictionary (Unordered):");
        //foreach (var pair in dict)
        //{
        //    Console.WriteLine($"Author: {pair.Key.Name}");
        //    foreach (var book in pair.Value)
        //        Console.WriteLine("  - " + book.Title);
        //}

        // SortedDictionary: same as above but sorted by author name
        //var sortedDict = new SortedDictionary<string, List<Book>>();
        //foreach (var book in books)
        //{
        //    var key = book.Author.Name;
        //    if (!sortedDict.ContainsKey(key))
        //        sortedDict[key] = new List<Book>();
        //    sortedDict[key].Add(book);
        //}

        //Console.WriteLine("\nSortedDictionary (Sorted by author name):");
        //foreach (var pair in sortedDict)
        //{
        //    Console.WriteLine($"Author: {pair.Key}");
        //    foreach (var book in pair.Value)
        //        Console.WriteLine("  - " + book.Title);
        //}

        // ImmutableSortedDictionary: demonstrate immutability
        //var builder = ImmutableSortedDictionary.CreateBuilder<string, int>();
        //builder["Clean Code"] = 500;
        //builder["AI for Kids"] = 300;
        //builder["Deep Learning"] = 450;

        //var immutableDict = builder.ToImmutable();

        //Console.WriteLine("\nImmutableSortedDictionary (Book price by title):");
        //foreach (var kvp in immutableDict)
        //    Console.WriteLine($"{kvp.Key}: ${kvp.Value}");

        // HashSet check: show that reused authors are shared instances
        //Console.WriteLine("\nAuthor Pool (Flyweight):");
        //foreach (var a in authorPool)
        //    Console.WriteLine($"Author object: {a.Name}");

        #endregion

        #region Caching
        //var service = new BookService();
        //var cachedService = new CachedBookService(service, cacheSize: 2);

        //Console.WriteLine("\n--- Transparent Cache in Action ---");
        //var a1 = new Author("Frank Herbert");
        //var a2 = new Author("Frank Herbert");
        //var cache = new TransparentCache<Author>();

        //var ca1 = cache.GetOrAdd(a1);
        //var ca2 = cache.GetOrAdd(a2);
        //Console.WriteLine($"Same instance? {ReferenceEquals(ca1, ca2)}");

        //Console.WriteLine("\n--- LRU Caching BookService ---");
        //Console.WriteLine(cachedService.GetBookByTitle("Dune"));    // [Fetch]
        //Console.WriteLine(cachedService.GetBookByTitle("1984"));    // [Fetch]
        //Console.WriteLine(cachedService.GetBookByTitle("Dune"));    // [cache hit]
        //Console.WriteLine(cachedService.GetBookByTitle("1984"));    // [cache hit]

        #endregion

        #region Percentile and Outliers
        // Comment OrderedBookList in Variance -- Because added a new method in IorderedList
        //var books = new List<Book>
        //{
        //    new Book("Zoo"), new Book("Apple"), new Book("Monkey"),
        //    new Book("Dog"), new Book("Car"), new Book("Ant"), new Book("Boat")
        //};

        //var sortedBooks = new FullySortedList<Book>(books, new BookComparer());

        //// Remove 20% outliers (10% top, 10% bottom)
        //var trimmed = sortedBooks.RemoveOutliers(0.2);

        //// Get median
        //var reader = new OrderedPercentilesReader<Book>(trimmed);
        //var median = reader.GetPercentile(0.5);

        //Console.WriteLine("Books after removing outliers:");
        //foreach (var book in trimmed)
        //    Console.WriteLine(book);

        //Console.WriteLine($"\nMedian Book: {median}");
        #endregion

        #region Sliding Window and Monotonic queue

        //    // Slidig Window
        //    var window = new SlidingWindow<BookEntry>(
        //    TimeSpan.FromSeconds(30),
        //    b => b.TimeAdded
        //);

        //        DateTime now = DateTime.Now;

        //        var books = new List<BookEntry>
        //        {
        //            new("Book A", 40, now),                      // 0s
        //            new("Book B", 50, now.AddSeconds(10)),      // 10s
        //            new("Book C", 20, now.AddSeconds(20)),      // 20s
        //            new("Book D", 90, now.AddSeconds(35)),      // 35s (A falls out)
        //            new("Book E", 30, now.AddSeconds(50)),      // 50s (B falls out)
        //        };

            //var monoQueue = new MonotonicQueue(); // To find max and Min

        //    foreach (var book in books)
        //    {
        //        window.Add(book);
        //        monoQueue.Push(book);

        //        Console.WriteLine($"\nTime: {book.TimeAdded:HH:mm:ss}");
        //        Console.WriteLine($"Books in last 30s: {window.Count}");
        //        Console.WriteLine($"Total price: ${window.TotalPrice(b => b.Price)}");

        //    var max = window.MaxPriceItem(b => b.Price);
        //    Console.WriteLine($"Most expensive Using Window: {max?.Title} - ${max?.Price}");

        //    // Mono Queue

        //    var max2 = monoQueue.Max();
        //    Console.WriteLine($"Most expensive Using MonoQueue: {max2?.Title} - ${max2?.Price}");
        //}
        #endregion

        #region Max From Queue Using Stack
        var q = new MaxQueue();

        q.Enqueue(3);
        q.Enqueue(1);
        q.Enqueue(5);
        q.Enqueue(2);

        Console.WriteLine($"Max: {q.GetMax()}"); // Should print 5

        Console.WriteLine($"Dequeued: {q.Dequeue()}"); // Removes 3
        Console.WriteLine($"Max: {q.GetMax()}"); // Should still print 5

        q.Dequeue(); // Removes 1
        Console.WriteLine($"Max: {q.GetMax()}"); // Should still print 5

        q.Dequeue(); // Removes 5
        Console.WriteLine($"Max: {q.GetMax()}"); // Should print 2

        #endregion
    }
}
