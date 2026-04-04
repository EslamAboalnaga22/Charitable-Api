using CheritableApi_CleanArch_CQRS.Core.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Core
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AutoMapperConfig>(configuration.GetSection(AutoMapperConfig.Key));

            return services;
        }
    }
}
