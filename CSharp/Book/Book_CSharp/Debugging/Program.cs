using BookApp;
using Debugging.Classes;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole(); // Logs to Console
    builder.SetMinimumLevel(LogLevel.Information);
});

ILogger<BookManager> logger = loggerFactory.CreateLogger<BookManager>();

CustomDebugConfig.ConfigureDebugging();
BookManager manager = new BookManager(logger);    // BookManager(logger)
bool running = true;

while (running)
{
    Console.WriteLine("\n=== Book Menu ===");
    Console.WriteLine("1. Add Book");
    Console.WriteLine("2. View All Books");
    Console.WriteLine("3. Total Pages");
    Console.WriteLine("4. Exit");
    Console.Write("Enter choice: ");
    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            manager.AddBook();
            break;
        case "2":
            manager.ViewBooks();
            break;
        case "3":
            manager.ShowTotalPages();
            //Debugger.Launch(); // Launch forcefully
            break;
        case "4":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}