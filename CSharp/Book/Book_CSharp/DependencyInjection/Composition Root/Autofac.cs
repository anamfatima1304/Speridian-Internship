using Autofac;
using Autofac.Extras.DynamicProxy;
using DependencyInjection.Classes;
using DependencyInjection.Interceptors;
using DependencyInjection.Interfaces;
using DependencyInjection.Options;
using Microsoft.Extensions.Configuration;

namespace DependencyInjection
{
    public class AutofacRegis : Module
    {
        private readonly IConfiguration _configuration;

        public AutofacRegis(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void Load(ContainerBuilder builder)
        {
            // Bind configuration section
            var options = new BookRepositoryOptions();
            _configuration.GetSection(BookRepositoryOptions.SectionName).Bind(options);

            // Register options as singleton
            builder.RegisterInstance(options).As<BookRepositoryOptions>().SingleInstance();

            // Register interceptor
            builder.RegisterType<LoggingInterceptor>();

            // Assembly scanning for singleton services (BookRepository, BookStatistics)
            builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
                   .Where(t => t == typeof(BookRepository) || t == typeof(BookStatistics))
                   .AsImplementedInterfaces()
                   .SingleInstance(); // <-- Assembly scanning

            // Register formatters
            builder.RegisterType<BookFormatter>().AsSelf();
            builder.RegisterType<NewBookFormatter>().AsSelf();

            // A/B Testing registration
            builder.Register<IBookFormatter>(ctx =>
            {
                var opts = ctx.Resolve<BookRepositoryOptions>();
                return opts.EnableNewFormatter
                    ? ctx.Resolve<NewBookFormatter>()
                    : ctx.Resolve<BookFormatter>();
            }).InstancePerDependency();

            // Register BookService with interception
            builder.RegisterType<BookService>()
                   .AsSelf()
                   .EnableClassInterceptors()
                   .InterceptedBy(typeof(LoggingInterceptor))
                   .InstancePerDependency();

            // Register Lazy<BookService> using a factory (safe and resolves correctly)
            builder.Register(c =>
            {
                var factory = c.Resolve<Func<BookService>>();
                return new Lazy<BookService>(() => factory());
            })
            .As<Lazy<BookService>>()
            .SingleInstance();

            // Register other transient services
            builder.RegisterType<BookPrinter>().AsSelf().InstancePerDependency();
            builder.RegisterType<BookTransformationContext>().AsSelf().InstancePerDependency();
        }
    }
}
