using CheritableApi_CleanArch_CQRS_JWT.Core.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CheritableApi_CleanArch_CQRS_JWT.Application
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddApplicationDI(this IServiceCollection services, IServiceProvider provider, IHostBuilder host)
        {
            // MediatR & CQRS
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DepencdencyInjection).Assembly));

            // Auto Mapper
            // services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            var SigningKey = provider.GetRequiredService<IOptions<AutoMapperConfig>>().Value.SigningKey;
            services.AddAutoMapper(cfg => cfg.LicenseKey = SigningKey, AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }
    }
}
