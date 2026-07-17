using Retry_CircuitBreaker_Using_Polly.Resilience;
using Retry_CircuitBreaker_Using_Polly.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// HttpClient Factory
builder.Services.AddHttpClient<IOrderServices, OrderServices>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7007/");
})
    .AddResilienceHandler("order-pipeline", OrderPipeline.Configure); ;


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
