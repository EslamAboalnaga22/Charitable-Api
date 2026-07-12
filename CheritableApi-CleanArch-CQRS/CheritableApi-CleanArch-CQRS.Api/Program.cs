using CheritableApi_CleanArch_CQRS.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var serviceProvider = builder.Services.BuildServiceProvider();

builder.Services.AddApiDI(builder.Configuration, serviceProvider, builder.Host);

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

// CORS
app.UseCors("AllowAll");

// Response Caching
app.UseResponseCaching();

// Response Caching
app.UseOutputCache();

// Rate Limiting
app.UseRateLimiter();

// Request Timeout
app.UseRequestTimeouts();

app.UseHttpsRedirection();

app.UseAuthorization();



// Exception Handling
//app.UseExceptionHandler();

app.MapControllers();

app.Run();
