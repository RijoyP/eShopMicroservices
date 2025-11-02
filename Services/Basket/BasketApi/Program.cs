using BasketApi.Data;
using BasketApi.Models;
using BuildingBlocks.Behaviors;
using BuildingBlocks.Exceptions.Handler;
using BuildingBlocksMessaging.MassTransit;
using Carter;
using CommonLogging;
using DiscountApi.Protos;
using Marten;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Polly;
using Polly.Extensions.Http;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddOpenBehavior(typeof(ValidationBehaviors<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddMarten(config =>
{
    config.Connection(builder.Configuration.GetConnectionString("Database")!);
    config.Schema.For<ShoppingCart>().Identity(o => o.UserName);
}).UseLightweightSessions();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = builder.Configuration["AuthAD:Authority"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanReadOrders", policy =>
        policy.RequireRole("reader", "admin")); // both can read

    options.AddPolicy("CanWriteOrders", policy =>
        policy.RequireRole("admin")); // only admin can write
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CorrelationIdHandler>();

//// Base URL for Discount API (can come from configuration)
//builder.Services.AddHttpClient("DiscountClient", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["GrpcSetting:DockerInsideUrl"]!); // inside Docker network
//})
////.AddHttpMessageHandler<CorrelatedHttpClientHandler>() // propagate correlation id
//.AddPolicyHandler(GetRetryPolicy())
//.AddPolicyHandler(GetCircuitBreakerPolicy())
//.AddHttpMessageHandler<CorrelationIdHandler>();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(Microsoft.Extensions.Logging.ILogger logger) =>
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => (int)msg.StatusCode == 429)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryAttempt, context) =>
            {
                logger.LogWarning("Retrying gRPC call attempt {RetryAttempt} after {TimeSpan}s delay.", retryAttempt, timespan.TotalSeconds);
            });

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(Microsoft.Extensions.Logging.ILogger logger) =>
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 3,
            durationOfBreak: TimeSpan.FromSeconds(30),
            onBreak: (outcome, timespan) =>
            {
                logger.LogError("Circuit breaker opened for {TimeSpan}s due to {Reason}.", timespan.TotalSeconds, outcome.Exception?.Message ?? outcome.Result.ReasonPhrase);
            },
            onReset: () =>
            {
                logger.LogInformation("Circuit breaker reset — normal operation resumed.");
            }
        );

builder.Services.AddScoped<IBasketRepository, BasketRepository>();
builder.Services.Decorate<IBasketRepository, CashedBasketRepository>();

builder.Services.AddStackExchangeRedisCache(config =>
{
    config.Configuration = builder.Configuration.GetConnectionString("Redis");
});

builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSetting:DiscountUrl"]!);
})
.AddInterceptor<CorrelationIdInterceptor>()
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
    return handler;
})
.AddPolicyHandler((sp, request) =>
{
    var logger = sp.GetRequiredService<ILogger<Program>>();
    return GetRetryPolicy(logger);
})
.AddPolicyHandler((sp, request) =>
{
    var logger = sp.GetRequiredService<ILogger<Program>>();
    return GetCircuitBreakerPolicy(logger);
}); ;

builder.Services.AddMessageBrocker(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!)
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!);

//replace this decorate in scrutor
//builder.Services.AddScoped<IBasketRepository, CashedBasketRepository>(provier =>
//{
//    var basketRespository = provier.GetRequiredService<BasketRepository>();
//    return new CashedBasketRepository(basketRespository, provier.GetRequiredService<IDistributedCache>());

//});

builder.Services.AddExceptionHandler<CustomExceptionHandler>();


builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("BasketAPI"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddZipkinExporter(o => o.Endpoint = new Uri(builder.Configuration["Monitoring:ZipkinUri"]!))
        .AddOtlpExporter(o => o.Endpoint = new Uri(builder.Configuration["Monitoring:JaegerUri"]!))
    )
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()     // CPU, memory, GC
        .AddProcessInstrumentation()     // process stats
        .AddPrometheusExporter()         // exposes /metrics
    );

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Host.UseSerilog(Logging.configureLogger);

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.MapCarter();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(opt => { });
app.MapPrometheusScrapingEndpoint();
// Add health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

app.Run();