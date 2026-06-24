using CheritableApi_CleanArch_CQRS.Application.Behaviors.ErrorHandling;
using CheritableApi_CleanArch_CQRS.Core.DTOs;
using FluentValidation;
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
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DepencdencyInjection).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehaviors<,>));
            });
            

            // Auto Mapper
            // services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            var SigningKey = provider.GetRequiredService<IOptions<AutoMapperConfig>>().Value.SigningKey;
            services.AddAutoMapper(cfg => cfg.LicenseKey = SigningKey, AppDomain.CurrentDomain.GetAssemblies());

            // Serilog
            host.UseSerilog((context, loggerConfig) =>
            {
                loggerConfig.ReadFrom.Configuration(context.Configuration);
            });

            // Fluent Validation
            services.AddValidatorsFromAssembly(typeof(DepencdencyInjection).Assembly);

            return services;
        }
    }
}
