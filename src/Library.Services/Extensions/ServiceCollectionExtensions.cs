using Grosshandel.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Services.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection _serviceCollection)
    {
        return _serviceCollection
            .AddScoped<MailService>();
    }
}