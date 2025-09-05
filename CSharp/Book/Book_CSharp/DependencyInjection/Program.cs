using Autofac;
using Autofac.Extensions.DependencyInjection;
using DependencyInjection;
using DependencyInjection.Classes;
using DependencyInjection.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using static System.Formats.Asn1.AsnWriter;

#region Creating Host in Program File
//using IHost host = Host.CreateDefaultBuilder(args)
//                .ConfigureServices((context, services) =>
//                {
//                    // Singleton: One instance throughout the app
//                    services.AddSingleton<IBookRepository, BookRepository>();
//                    services.AddSingleton<IBookStatistics, BookStatistics>();


//                    // Scoped: One per book transformation
//                    services.AddScoped<IBookTransformationContext, BookTransformationContext>();
//                    services.AddScoped<ITitleTransformer, TitleTransformer>();

//                    // Transient: New instance every time requested
//                    services.AddTransient<IBookFormatter, BookFormatter>();
//                    services.AddTransient<BookService>();
//                    services.AddTransient<BookPrinter>();
//                }).Build();
#endregion

#region Creating Host using Autofac
//var builder = Host.CreateDefaultBuilder(args)
//        .UseServiceProviderFactory(new AutofacServiceProviderFactory())
//        .ConfigureAppConfiguration((context, configBuilder) =>
//        {
//            configBuilder.SetBasePath(Directory.GetCurrentDirectory());
//            configBuilder.AddJsonFile("C:\\Users\\anam.fatima\\Desktop\\SperidianInternship\\CSharp\\Book\\Book_CSharp\\DependencyInjection\\appsettings.json", optional: false, reloadOnChange: true);
//        })
//        .ConfigureContainer<ContainerBuilder>((context, containerBuilder) =>
//        {
//            // Register Autofac module and pass configuration
//            containerBuilder.RegisterModule(new AutofacRegis(context.Configuration));
//        })
//        .ConfigureServices(services =>
//        {
//            // Can still add Microsoft.Extensions services here if needed
//        });

//var host = builder.Build();

#endregion

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddBookAppGroups(context.Configuration); // Use the centralized DI setup
    })
    .Build();


#region Creating Objects using Host
//var printer = host.Services.GetRequiredService<BookPrinter>();
//printer.PrintBooks();

//var printer2 = host.Services.GetRequiredService<BookPrinter>();

//// Get singleton stats and write to file
//var stats = host.Services.GetRequiredService<IBookStatistics>();
//string statsSummary = stats.GetStatistics();
//Console.WriteLine(statsSummary);

//// Calling Scopped
//var scope = host.Services.CreateScope();
//var context = scope.ServiceProvider.GetRequiredService<IBookTransformationContext>();
//context.Book = new Book { Title = "clean code", Author = "Robert C. Martin", Price = 39.99 };

//var transformer = scope.ServiceProvider.GetRequiredService<ITitleTransformer>();
//transformer.Transform();
//Console.WriteLine(context.IsTransformed);

#endregion

#region creating objects of same transformers
//var scope = host.Services.CreateScope();
//var context = scope.ServiceProvider.GetRequiredService<IBookTransformationContext>();
//var book = new Book { Title = "   hello world" };
//context.Book = book;
//var transformers = scope.ServiceProvider.GetRequiredService<IEnumerable<ITitleTransformer>>();

//foreach (var transform in transformers)
//{
//    transform.Transform();
//}

#endregion

#region Multiple Interfaces on Same Class
//var writer = host.Services.GetRequiredService<IWriteImportStatistics>();
//var reader = host.Services.GetRequiredService<IGetImportStatistics>();

//writer.Increment();
//writer.Increment();

//Console.WriteLine($"Read Count: {reader.GetCount()}"); // Output: 2

#endregion

#region Passing Value to Constructor using BookFactory
//using var scope = host.Services.CreateScope();
//var bookFactory = scope.ServiceProvider.GetRequiredService<IBookFactory>();

//Console.Write("Enter a title prefix: ");
//string prefix = Console.ReadLine();

//Book book = bookFactory.Create(prefix, "The Alchemist", "Paulo Coelho", 799.99);

//Console.WriteLine($"Book Created: {book.Title}, {book.Author}, {book.Price}");
#endregion

#region A/B Testing
//var printer = host.Services.GetRequiredService<BookPrinter>();
//printer.PrintBooks();
#endregion

#region Interception (Auto Run Code) with AutoFac
//using var scope = host.Services.CreateScope();
//var lazyService = scope.ServiceProvider.GetRequiredService<Lazy<BookService>>();

//// Interceptor will log before & after this call
//var formattedBooks = lazyService.Value.GetFormattedBooks();
//foreach (var book in formattedBooks)
//    Console.WriteLine(book);
#endregion