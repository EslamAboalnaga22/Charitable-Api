using CheritableApi_CleanArch_CQRS.Application.Behaviors.ErrorHandling;
using CheritableApi_CleanArch_CQRS.Core.DTOs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using Microsoft.Extensions.Caching.Hybrid;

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

            // Output Cache
            services.AddOutputCache(option =>
            {
                option.AddBasePolicy(builder =>
                {
                     builder.Expire(TimeSpan.FromSeconds(30));
                });

                option.AddPolicy("MonthlyRecordDetailsPolicy", builder =>
                {
                    builder.Expire(TimeSpan.FromSeconds(60));
                    builder.SetVaryByRouteValue("id");
                    builder.Tag("monthly-record-id");
                    builder.SetLocking(true);
                });
            });

            // Hybrid Cache
            services.AddHybridCache(options =>
            {
                options.MaximumKeyLength = 30; // 30 characters for cache keys

                options.MaximumPayloadBytes = 1024 * 1024 * 1; // max size can save in payload is 1 MB 

                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromSeconds(30),
                };
            });

            return services;
        }
    }
}
