using CharitableApi_Simple.Data;
using CharitableApi_Simple.Models;
using CharitableApi_Simple.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Conofiguration
var connectionString = builder.Configuration.GetConnectionString("defaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IFamilyService, FamilyService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IAllService<MonthlyRecord>, MonthlyReocrdService>();
builder.Services.AddScoped<IAllService<Support>, SupportService>();
builder.Services.AddScoped<IAllService<MonthlySupport>, MonthlySupportService>();
builder.Services.AddScoped<IAllService<Donation>, DonationService>();
builder.Services.AddScoped<IAllService<Expense>, ExpenseService>();
builder.Services.AddScoped<IFinalReportService, FinalReportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/openapi/v1.json", "API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
