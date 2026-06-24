using CheritableApi_CleanArch_CQRS_JWT.Core.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CheritableApi_CleanArch_CQRS_JWT.Core
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AutoMapperConfig>(configuration.GetSection(AutoMapperConfig.Key));

            services.Configure<JWT>(configuration.GetSection(JWT.Name));

            return services;
        }
    }
}
