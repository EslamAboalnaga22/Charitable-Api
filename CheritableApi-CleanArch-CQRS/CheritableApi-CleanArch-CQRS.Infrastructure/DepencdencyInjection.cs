using CharitableApi_Simple.Services;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Infrastructure.Data;
using CheritableApi_CleanArch_CQRS.Infrastructure.GlobalErrorHandling;
using CheritableApi_CleanArch_CQRS.Infrastructure.Services;
using CheritableApi_CleanArch_CQRS.Infrastructure.Services.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CheritableApi_CleanArch_CQRS.Infrastructure
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("defaultConnection");
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseLazyLoadingProxies();
                opt.UseSqlServer(connectionString);
            });


            // InMemory Caching
            services.AddMemoryCache();
            services.AddScoped<IInMemeoryService, InMemoryService>();

            // Distributed Caching
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
                options.InstanceName = "RedisCache_";
            });
            services.AddScoped<IRedisCacheService, RedisCacheService>();

            services.AddScoped<IAllService<Family>, FamilyService>();
            services.AddScoped<IAllService<Member>, MemberSerivce>();
            services.AddScoped<IAllService<MonthlyRecord>, MonthlyReocrdService>();
            services.AddScoped<IAllService<MonthlyRecord>, MonthlyReocrdService>();

            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            return services;
        }
    }
}
