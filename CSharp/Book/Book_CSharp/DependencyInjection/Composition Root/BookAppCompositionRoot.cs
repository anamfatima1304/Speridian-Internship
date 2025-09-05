using DependencyInjection;
using DependencyInjection.Classes;
using DependencyInjection.DI;
using DependencyInjection.Interfaces;
using DependencyInjection.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public static class BookAppCompositionRoot
{
    public static IServiceCollection AddBookApp(this IServiceCollection services)
    {
        // Singleton: Global instances
        services.TryAddSingleton<IBookRepository, BookRepository>();
        services.TryAddSingleton<IBookStatistics, BookStatistics>();

        // Scoped: One per book transformation
        services.TryAddScoped<IBookTransformationContext, BookTransformationContext>();
        services.TryAddScoped<ITitleTransformer, TitleTransformer>();

        // Transient: New instance per request
        services.TryAddTransient<IBookFormatter, BookFormatter>();
        services.TryAddTransient<BookService>();
        services.TryAddTransient<BookPrinter>();
        services.TryAddTransient<IBookTransformationContext>();

        return services;
    }

    public static IServiceCollection AddBookAppGroups(this IServiceCollection services, IConfiguration configuration)
    {
        // Chain other registration groups
        // Configure Options pattern
        services.AddOptions<BookRepositoryOptions>()
                .Bind(configuration.GetSection(BookRepositoryOptions.SectionName));


        return services
            .AddBookAppLogic()
            .AddBookAppTransformations();
    }
}
