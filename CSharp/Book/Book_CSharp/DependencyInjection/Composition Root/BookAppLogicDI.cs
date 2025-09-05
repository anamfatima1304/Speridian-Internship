using DependencyInjection.Classes;
using DependencyInjection.Interfaces;
using DependencyInjection.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace DependencyInjection.DI
{
    public static class BookAppLogicDI
    {
        public static IServiceCollection AddBookAppLogic(this IServiceCollection services)
        {
            // Singleton: Global stats & repo
            services.TryAddSingleton<IBookRepository, BookRepository>();
            services.TryAddSingleton<IBookStatistics, BookStatistics>();

            // Transient: Main logic components
            services.AddTransient<Book>();
            services.AddTransient<IBookFactory, BookFactory>();

            services.AddTransient<BookFormatter>();
            services.AddTransient<NewBookFormatter>();

            // Adding with A/B Testing
            services.AddTransient<IBookFormatter>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<BookRepositoryOptions>>().Value;
                return options.EnableNewFormatter
                    ? sp.GetRequiredService<NewBookFormatter>()
                    : sp.GetRequiredService<BookFormatter>();
            });

            services.TryAddTransient<BookService>();

            //Lazy<BookService> registration
            services.AddTransient<Lazy<BookService>>(sp =>
                new Lazy<BookService>(() => sp.GetRequiredService<BookService>())
            );

            services.TryAddTransient<BookPrinter>();
            services.TryAddTransient<BookTransformationContext>();

            // Redirect both interfaces to the same instance
            services.AddSingleton<ImportStatistics>();

            services.AddSingleton<IGetImportStatistics>(sp => sp.GetRequiredService<ImportStatistics>());
            services.AddSingleton<IWriteImportStatistics>(sp => sp.GetRequiredService<ImportStatistics>());

            return services;
        }
    }
}
