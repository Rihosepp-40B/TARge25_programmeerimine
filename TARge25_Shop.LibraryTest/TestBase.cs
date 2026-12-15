using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TARge25_Shop.ApplicationServices.Services.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;
using TARge25_Shop.LibraryTest.Macros;
using TARge25_Shop.LibraryTest.Mock;

namespace TARge25_Shop.LibraryTest
{
    public abstract class TestBase : IDisposable
    {
        protected IServiceProvider serviceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);

            serviceProvider = services.BuildServiceProvider();
        }

        protected virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<ILoanServices, LoanServices>();
            services.AddScoped<IReaderServices, ReaderServices>();
            services.AddScoped<IHostEnvironment, MockIHostEnvironment>();

            services.AddDbContext<TARge25_ShopContext>(
                x =>
                {
                    x.UseInMemoryDatabase("TEST");
                    x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                });
            RegisterMacros(services);
        }

        public void RegisterMacros(IServiceCollection services)
        {
            var macroBaseType = typeof(IMacros);

            var macros = macroBaseType.Assembly.GetTypes()
                .Where(t => macroBaseType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var macro in macros)
            {
                services.AddSingleton(macro);
            }
        }

        protected T Svc<T>()
        {
            return serviceProvider.GetService<T>();
        }

        public void Dispose()
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<TARge25_ShopContext>();
                context?.Database.EnsureDeleted();
            }

            if (serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
