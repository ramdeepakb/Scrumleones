using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrumleones.Data.Interceptors;
using Scrumleones.Data.Repositories;

namespace Scrumleones.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<QueryCountInterceptor>();
        services.AddScoped<IQueryCounter>(sp => sp.GetRequiredService<QueryCountInterceptor>());

        services.AddDbContext<ScrumContext>((sp, options) =>
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")!;
            QueryCountInterceptor interceptor = sp.GetRequiredService<QueryCountInterceptor>();
            options.UseLazyLoadingProxies();
            options.UseSqlServer(connectionString);
            options.AddInterceptors(interceptor);
        });

        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();

        return services;
    }
}
