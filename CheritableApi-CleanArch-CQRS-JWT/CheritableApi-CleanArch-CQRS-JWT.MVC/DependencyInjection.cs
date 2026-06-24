using CheritableApi_CleanArch_CQRS_JWT.Application;
using CheritableApi_CleanArch_CQRS_JWT.Core;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services, IConfiguration configuration, IServiceProvider provider, IHostBuilder host)
        {
            services.AddApplicationDI(provider, host)
                .AddInfrastructureDI(configuration, provider)
                .AddCoreDI(configuration);

            return services;
        }
    }
}
