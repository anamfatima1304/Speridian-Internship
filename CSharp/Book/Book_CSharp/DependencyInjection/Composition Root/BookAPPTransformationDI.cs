using DependencyInjection.Classes;
using DependencyInjection.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DependencyInjection.DI
{
    public static class BookAppTransformationsDI
    {
        public static IServiceCollection AddBookAppTransformations(this IServiceCollection services)
        {
            // Scoped: Transformation context and operations
            services.TryAddScoped<IBookTransformationContext, BookTransformationContext>();

            // Optional Dependencies
            bool enableRealTransformations = true; // make this configurable if needed

            if (enableRealTransformations)
            {
                services.AddScoped<ITitleTransformer, WhitespaceTitleTransformer>();
                services.AddScoped<ITitleTransformer, TitleTransformer>();
            }
            else
            {
                services.AddScoped<ITitleTransformer, NullTitleTransformer>();
            }
            return services;
        }
    }
}
