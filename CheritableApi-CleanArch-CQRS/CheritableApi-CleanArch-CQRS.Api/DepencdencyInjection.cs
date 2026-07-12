using CheritableApi_CleanArch_CQRS.Application;
using CheritableApi_CleanArch_CQRS.Core;
using CheritableApi_CleanArch_CQRS.Core.DTOs;
using CheritableApi_CleanArch_CQRS.Infrastructure;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;
using Microsoft.Extensions.DependencyInjection;     
using Microsoft.AspNetCore.OutputCaching;

namespace CheritableApi_CleanArch_CQRS.Api
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services, IConfiguration configuration, IServiceProvider provider, IHostBuilder host)
        {
            services.AddApplicationDI(provider,host)
                .AddInfrastructureDI(configuration)
                .AddCoreDI(configuration); 

            services.Configure<FormOptions>(options => {
                options.ValueCountLimit = 4096;
            });


            // Rate Limiting
            services.AddRateLimiter(option =>
            {
                //option.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                option.AddSlidingWindowLimiter("SlidingWindowPolicy", opt =>
                {
                    opt.Window = TimeSpan.FromSeconds(2);
                    opt.PermitLimit = 4;
                    opt.QueueLimit = 2;
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.SegmentsPerWindow = 3;
                })
                    .RejectionStatusCode = 429;
            });


            // Request Timeout
            // services.AddRequestTimeouts();
            services.AddRequestTimeouts(option =>
            {
                option.AddPolicy("LessThanOneSecond", TimeSpan.FromSeconds(5));
            });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin()
                                    .AllowAnyMethod()
                                    .AllowAnyHeader());
            });

            // Response Caching
            services.AddResponseCaching();

            return services;
        }
    }
}
