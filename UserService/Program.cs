using UserService.Repositories;
using System.Text.Json.Serialization;
using NLog;
using NLog.Web;
using Scalar.AspNetCore;
using UserService.Messaging;

var logger = NLog.LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

logger.Debug("start min service");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter()
            );
        });

    builder.Services.AddOpenApi();

    builder.Services.AddScoped<IUserRepository, UserRepository>();
    
    // Register RabbitMQ
    builder.Services.AddSingleton<RabbitMqConnection>();
    builder.Services.AddScoped<IRabbitMqPublisher, RabbitMqPublisher>();

    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Host.UseNLog();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // 1. Lav OpenAPI endepunkt (defaults to /openapi/v1.json)
        app.MapOpenApi();
// 2. Start Scalar webUI (default: /scalar/v1)
        app.MapScalarApiReference();
    }

    app.UseHttpsRedirection();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}