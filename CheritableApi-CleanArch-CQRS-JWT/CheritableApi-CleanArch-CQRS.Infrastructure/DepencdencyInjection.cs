using CharitableApi_Simple.Services;
using CheritableApi_CleanArch_CQRS_JWT.Core.DTOs;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Infrastructure
{
    public static class DepencdencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, IConfiguration configuration, IServiceProvider provider)
        {
            services.AddIdentity<ApplicationUser, IdentityRole<int>>(opt =>
            {
                opt.Password.RequireDigit = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 6;
                opt.User.AllowedUserNameCharacters = string.Empty;            
            })
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<AppDbContext>();

            var connectionString = configuration.GetConnectionString("defaultConnection");
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseLazyLoadingProxies();
                opt.UseSqlServer(connectionString);
            });


            //Configuration JWT Bearer --> [Authorize]
            var key = provider.GetRequiredService<IOptions<JWT>>().Value.Key;
            var issuer = provider.GetRequiredService<IOptions<JWT>>().Value.Issuer;
            var audience = provider.GetRequiredService<IOptions<JWT>>().Value.Audience;
            //services.AddAuthentication(option =>
            //{
            //    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //})
            //    .AddJwtBearer(o =>
            //    {
            //        o.RequireHttpsMetadata = false;
            //        o.SaveToken = false;
            //        o.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuerSigningKey = true,
            //            ValidateIssuer = true,
            //            ValidateAudience = true,
            //            ValidateLifetime = true,
            //            ValidIssuer = issuer,
            //            ValidAudience = audience,
            //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            //            ClockSkew = TimeSpan.Zero
            //        };
            //    });



            services.AddScoped<IAllService<Family>, FamilyService>();
            services.AddScoped<IAllService<ApplicationUser>, UserSerivce>();
            services.AddScoped<IAllService<MonthlyRecord>, MonthlyReocrdService>();
            services.AddScoped<IAllService<Support>, SupportService>();
            services.AddScoped<IAllService<MonthlySupport>, MonthlySupportService>();
            services.AddScoped<IAllService<Expense>, ExpenseService>();
            services.AddScoped<IAllService<Donation>, DonationService>();

            return services;
        }
    }
}
