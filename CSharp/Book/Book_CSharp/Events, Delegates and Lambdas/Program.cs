using System;
using Events__Delegates_and_Lambdas.Classes;

var notifyInventory = new BookPublishedHandler(Utilities.NotifyInventorySystem);
var notifyAuthor = new BookPublishedHandler(Utilities.NotifyAuthor);

// Calling the delegates Only -- Not Working
//notifyInventory(100, BookGenre.Fiction);
//notifyAuthor(100, BookGenre.Fiction);

// Creating Event
Events bookEvents = new Events();

// Subscribing to the Event
//bookEvents.PagePublished += new EventHandler<PagePublishedEventArgs>(Utilities.BookEvents_BookPublished);
//bookEvents.PublishingCompleted += new EventHandler(Utilities.BookEvents_WorkCompleted);

// Using Delegate Inference
//bookEvents.PagePublished += Utilities.BookEvents_BookPublished;
//bookEvents.PublishingCompleted += Utilities.BookEvents_WorkCompleted;

// Using Lambdas
bookEvents.PagePublished += (s,e) => Console.WriteLine($"[Event Handler] Page {e.PageNumber} of {e.Genre} book has been published.");
bookEvents.PublishingCompleted += (s, e) => Console.WriteLine($"[Event Handler] Book has been published completely.");

// Start publishing 
bookEvents.PublishBook(5, BookGenre.Science);

// Using Lambdas
Lambdas.FilterBooks();

// Action<T> Delegate
Action<int, int> myAction = (x, y) => Console.WriteLine("Sum: " + (x + y));
Action<int, int> myMultiplyAction = (x, y) => Console.WriteLine("Product: " + (x * y));

// Call ProcessAction with both actions
Utilities.ProcessAction(5, 7, myAction);           // Output: Sum: 12
Utilities.ProcessAction(2, 3, myMultiplyAction);   // Output: Product: 6

// Func<T,T,T> Delegate
Func<int, int, int> add = (x, y) => x + y;
Func<int, int, int> multiply = (x, y) => x * y;

// Call ProcessFunc with both funcs
int result1 = Utilities.ProcessFunc(5, 3, add);
Console.WriteLine($"Addition Result: {result1}");

int result2 = Utilities.ProcessFunc(5, 3, multiply);     
Console.WriteLine($"Multiplication Result: {result2}");
