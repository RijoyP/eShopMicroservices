using BuildingBlocks.Exceptions.Handler;
using CommonLogging;
using DiscountApi.Data;
using DiscountApi.Services;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

builder.Services.AddDbContext<DiscountContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Database")!);
});

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("DiscountAPI"))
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

builder.Host.UseSerilog(Logging.configureLogger);

var app = builder.Build();
app.UseMigration();
app.UseMiddleware<CorrelationIdMiddleware>();
app.MapGrpcService<DiscountService>();
app.MapPrometheusScrapingEndpoint();
// Add health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));
app.Run();
