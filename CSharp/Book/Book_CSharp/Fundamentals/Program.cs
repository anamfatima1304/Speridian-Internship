// See https://aka.ms/new-console-template for more information

using Fundamentals.Interfaces;
using System.Text;
using TheBookWorld;

////---------------------- Basic Syntax -----------------------------
////---------------------- Understanding C#  ------------------------
////------------------------------------------------------------------

# region

BasicFundamentals basics = new BasicFundamentals();

// 1. Show variable declarations and Console.WriteLine usage
basics.ShowBasicSyntax();

// 2. Demonstrate math, casting, and implicit types
basics.MathAndCasting();

// 3. Conditional checks using bool and logical operators
basics.ConditionalChecks();

// 4. Data type specific methods for int, char, etc.
basics.DataTypeMethods();

// 5. Working with DateTime and TimeSpan
basics.DateTimeDemo();

// 6. Boolean logic with conditions
basics.BooleanLogic();

// 7. If-else conditionals using user input
basics.Conditionals();

// 8. Date-based condition: Is it a new or old book?
basics.DateBasedCondition();

// 9. Using switch statement with DayOfWeek
basics.SwitchExample();

// 10. All types of loops (while, do-while, for)
basics.Loops();

// 11. Arrays
basics.WorkWithArrays();

// 12. Collections
basics.WorkWithCollections();
#endregion


////----------------------          Creating Menu         -----------------------------
////---------------------- Exception Handling & File Handling  ------------------------
////-----------------------------------------------------------------------------------

#region

List<Book> books = new List<Book>();
string userSelection = "1";

do
{
    try
    {
        Console.WriteLine("\n===== Book Menu =====");
        Console.WriteLine("1. Add New Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Save the Books");
        Console.WriteLine("4. Load the Books");
        Console.WriteLine("5. Load the Book By ID");
        Console.WriteLine("9. Exit");
        Console.Write("Enter your selection: ");
        userSelection = Console.ReadLine();

        switch (userSelection)
        {
            case "1":
                books.Add(Utilities.CreateBook());
                break;

            case "2":
                foreach (var book in books)
                    book.DisplayInfo();
                break;

            case "3":
                Utilities.CheckForExistingBookFile();
                Utilities.SaveBooks(books);
                break;

            case "4":
                Utilities.CheckForExistingBookFile();
                Utilities.LoadBooks(books);
                break;

            case "5":
                Utilities.LoadBookById(books);
                break;

            case "9":
                Console.WriteLine("Exiting...");
                break;

            default:
                Console.WriteLine("Invalid selection. Please try again.");
                break;
        }
    }
    catch (FormatException fe)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Input format is incorrect. Please try again.");
        Console.WriteLine($"Details: {fe.Message}");
    }
    catch (FileNotFoundException fnfe)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("The specified book file was not found.");
        Console.WriteLine($"Details: {fnfe.Message}");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("An unexpected error occurred.");
        Console.WriteLine($"Details: {ex.Message}");
    }
    finally
    {
        Console.ResetColor(); // Always reset the color at the end
    }
} while (userSelection != "9");

#endregion

////----------------------    Object Orientation     ----------------------------------
////----------------------   Working With Objects    ----------------------------------
////-----------------------------------------------------------------------------------

# region

// Creating first Book
Book Book1 = new Book(
    "The Forty Rules of Love",
    "Elif Shafak",
    368,
    39.99,
    new DateTime(2009, 2, 1),
    Genre.Fiction,
    false
);

Book1.DisplayInfo();
Book1.DisplayInfo(Book1.Title, Book1.Author);
string json = Book1.ConvertToJson();
Console.WriteLine(json);

Book Book2 = new Book(
    "Atomic Habits",
    "James Clear",
    320,
    45.00,
    null,
    Genre.SelfHelp
);

Book2.DisplayInfo();
Book2.DisplayInfo(Book2.Title, Book2.Author);

// Classes are reference type
Book Book3 = Book2;
Book2.Title = "Changed Atomic Habits";
Book3.DisplayInfo();

// Value type and reference type parameters
//Book1.ModifyValueAndReference(Book1.Title, ref Book1.Author); -- Can't be done if using getter setter
Book1.DisplayInfo();

// Strings are reference types TOOOOO 😃
string firstString = "Original Title";
string secondString = firstString;

secondString = "Changed Title";
Console.WriteLine("Second String: " + firstString); // not changed because strings are immutable

// Strings are immutable
// Use StringBuilder for performance
StringBuilder sb = new StringBuilder();
sb.Append("Title: The Forty Rules of Love");
sb.Append("\nAuthor: Elif Shafak");
sb.Append("\nPages: 368");
sb.Append("\nGenre: Fiction");
sb.Append("\nPrice: $39.99");
string bookInfo = sb.ToString();
Console.WriteLine(bookInfo);

// Custom types: Structs & Enumeration
Publisher p1 = new Publisher("Penguin Books", "UK");
p1.Display();
p1.Name = "New Name";
p1.Display();

// Using Static field
Console.WriteLine(Book.NumberOfBooks);

// Using static Method
Book.ShowWelcome();

// NULL class object
Book NullBook = null;
// NullBook.DisplayInfo(); // Will throw error

// Using records
BookRecord bookrecord1 = new("Atomic Habits", "James Clear", 19.99);
BookRecord bookrecord2 = new("Atomic Habits", "James Clear", 19.99);

Console.WriteLine(bookrecord1);
// bookrecord1.Title = "New Title"; // Cannot modify, record is immutable
Console.WriteLine("Checking Equality: " + (bookrecord1 == bookrecord2));

// Array of Books
Book[] BookList = new Book[] { Book1, Book2, Book3 };
foreach (Book book in BookList)
{
    book.DisplayInfo();
}

// Adding encapsulation to Book Class
// Creating Inhertited Class
Device kindle = new Device("Kindle", "Windows");

IBook myEbook = new EBook(
    "Digital Fortress",
    "Dan Brown",
    400,
    29.99,
    new DateTime(2000, 3, 1),
    Genre.Mystery,
    true,
    5.6,
    kindle
);

myEbook.DisplayInfo();
//Console.WriteLine(myEbook.ConvertToJson());
//myEbook.Download(); won't work when "Book myEBook" is used until polymorphism is used

// Now we have used polymorphism
myEbook.Download();
Console.WriteLine(myEbook.GetSummary());

#endregion