using Orders.Api.Adapters;
using Orders.Api.Services;
using Scalar.AspNetCore;
using Telemetry;

var builder = WebApplication.CreateBuilder(args);

var configBuilder = new ConfigurationBuilder();

configBuilder.SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
var configuration = configBuilder.AddEnvironmentVariables()
    .Build();

//builder.RegisterTelemetry;

builder.Services.AddScoped<IPriceAdapter, PriceAdapter>();
builder.Services.AddScoped<IPaymentAdapter, PaymentAdapter>();
builder.Services.AddScoped<IWarehouseAdapter, WarehouseAdapter>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.RegisterTelemetry(configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

