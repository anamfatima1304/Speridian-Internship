using Design_Patterns;
using Design_Patterns.Structural_Pattern.Bridge;

// Creational Patterns

#region Singelton
//// Only one Instance is created
//Singleton s1 = Singleton.GetInstance();
//Singleton s2 = Singleton.GetInstance();

//s1.ShowMessage();

//Console.WriteLine(s1 == s2);  // Output: True (Same instance)
#endregion

#region Factory Method
//IBook book1 = BookFactory.CreateBook("fiction");
//book1.PrintDetails();  // Output: This is a Fiction Book.

//IBook book2 = BookFactory.CreateBook("nonfiction");
//book2.PrintDetails();  // Output: This is a Non-Fiction Book.
#endregion

#region Abstract factory
//Console.WriteLine("USA Purchase:");
//var usaClient = new BookPurchaseClient(new USABookPurchaseFactory());
//usaClient.PrintCosts();

//Console.WriteLine("\nUK Purchase:");
//var ukClient = new BookPurchaseClient(new UKBookPurchaseFactory());
//ukClient.PrintCosts();
#endregion

#region Builder
//var fictionBook = new FictionDirector().CreateFictionBook();
//Console.WriteLine(fictionBook);

//var scienceBook = new ScienceDirector().CreateScienceBook();
//Console.WriteLine(scienceBook);

#endregion

#region Prototype
//var original = new BookPrototype
//{
//    Title = "Design Patterns",
//    Chapters = new List<string> { "Builder", "Factory", "Prototype" }
//};

//var shallow = original.ShallowCopy();
//var deep = original.DeepCopy();

//// Modify the shallow copy
//shallow.Title = "Design Patterns - Shallow Copy";
//shallow.Chapters[0] = "Modified Builder";

//// Modify the deep copy
//deep.Title = "Design Patterns - Deep Copy";
//deep.Chapters[1] = "Modified Factory";

//// OUTPUT
//Console.WriteLine("ORIGINAL:");
//Console.WriteLine(original.Title);                 // Design Patterns
//Console.WriteLine(string.Join(", ", original.Chapters));  // Modified Builder, Factory, Prototype

//Console.WriteLine("\nSHALLOW COPY:");
//Console.WriteLine(shallow.Title);                  // Design Patterns - Shallow Copy
//Console.WriteLine(string.Join(", ", shallow.Chapters));   // Modified Builder, Factory, Prototype

//Console.WriteLine("\nDEEP COPY:");
//Console.WriteLine(deep.Title);                     // Design Patterns - Deep Copy
//Console.WriteLine(string.Join(", ", deep.Chapters));      // Builder, Modified Factory, Prototype

#endregion

// Structural Patterns

#region Adapter
//OldPrinter oldPrinter = new OldPrinter();
//INewPrinter printer = new PrinterAdapter(oldPrinter);

//printer.PrintDocument("Hello Adapter Pattern!");
#endregion

#region Bridge
//var simpleBook = new BookBridge("Design Patterns", "Henry Smith", new SimpleFormatter());
//var fancyBook = new BookBridge("Design Patterns", "Henry Smith", new FancyFormatter());

//simpleBook.Display(); 
//fancyBook.Display();   
#endregion

#region Decorator
//IBookDeco myBook = new PhysicalBook();
//myBook = new AutographedBook(myBook);
//myBook = new GiftWrappedBook(myBook);

//Console.WriteLine(myBook.GetDescription());
//// Output: A physical copy of the book with an author's autograph wrapped as a gift
#endregion

#region Composite
//IShape circle = new Circle();
//IShape square = new Square();

//Group group = new Group();
//group.Add(circle);
//group.Add(square);

//group.Draw(); // Treats both leaves (circle, square) uniformly
#endregion

#region Facade 
//var publisher = new BookPublishingFacade();
//publisher.PublishBook();
#endregion

#region Proxy
//IBookProxy book = new BookProxy("Design Patterns");

//book.Display(); // Loads and displays
//book.Display(); // Only displays, no loading again
#endregion

#region FlyWeight
//var sharedData = new BookSharedData("Henry Smith", "English");

//var book1 = new BookFlyWeight("1984", sharedData);
//var book2 = new BookFlyWeight("Animal Farm", sharedData);

//book1.Display(); // '1984' published by Penguin in English
//book2.Display(); // 'Animal Farm' published by Penguin in English

#endregion

// Behavioral Patterns

#region Template
//BookPublisher novel = new NovelPublisher();
//novel.PublishBook();

//BookPublisher textbook = new TextbookPublisher();
//textbook.PublishBook();

#endregion

#region Strategy
//var book = new BookStrategy("C# Basics", 100);
//Console.WriteLine(book.GetFinalPrice()); // 100 (No discount)

//book.SetDiscountStrategy(new StudentDiscount());
//Console.WriteLine(book.GetFinalPrice()); // 90

//book.SetDiscountStrategy(new HolidayDiscount());
//Console.WriteLine(book.GetFinalPrice()); // 80
#endregion
  
#region Command
//var book = new BookCommand();
//var remote = new Remote();

//remote.Submit(new OpenCommand(book));  // Book opened.
//remote.Submit(new ReadCommand(book));  // Reading book...
//remote.Submit(new CloseCommand(book)); // Book closed.

#endregion

#region Memento
//var book = new Book { Title = "Design Patterns", Author = "Henry" };
//var originator = new BookOriginator(book);
//var history = new BookHistory();

//Console.WriteLine(book);  // Title: Design Patterns, Author: Henry

//history.Save(originator.Save());

//book.Title = "Refactoring";
//book.Author = "Martin Fowler";

//Console.WriteLine(book);  // Title: Refactoring, Author: Martin Fowler

//originator.Restore(history.Undo());

//Console.WriteLine(book);  // Title: Design Patterns, Author: Gamma
#endregion