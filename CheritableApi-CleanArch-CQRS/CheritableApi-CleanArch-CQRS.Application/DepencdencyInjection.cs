using CheritableApi_CleanArch_CQRS.Core.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Configuration;

namespace CheritableApi_CleanArch_CQRS.Application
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

            // Serilog
            host.UseSerilog((context, loggerConfig) =>
            {
                loggerConfig.ReadFrom.Configuration(context.Configuration);
            });

            return services;
        }
    }
}
