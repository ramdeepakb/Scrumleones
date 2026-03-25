using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrumleones.Application.Models;
using Scrumleones.Application.Services;

namespace Scrumleones.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppSettings>(configuration.GetSection("AppSettings"));

        services.AddHttpClient<ITemplateService, TemplateService>();
        services.AddHttpClient<ISubmissionService, SubmissionService>();

        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
