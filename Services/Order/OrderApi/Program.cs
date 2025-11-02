using BuildingBlocks.Exceptions.Handler;
using CommonLogging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Order.Application;
using Order.Infrastructure;
using Order.Infrastructure.Data.Extensions;
using OrderApi;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationServices(builder.Configuration)
    .AddInfrstructureServices(builder.Configuration)
    .AddApiServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://localhost:5001"; // AuthServer URL
        options.Audience = "orderApi";
        options.TokenValidationParameters.RoleClaimType = "role";
        options.RequireHttpsMetadata = false;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
    options.AddPolicy("ReaderOrAdmin", policy => policy.RequireRole("admin", "reader"));
});

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("OrderAPI"))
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

app.UseApiServices();

if (app.Environment.IsDevelopment())
{
    await app.InitializeDatabaseAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPrometheusScrapingEndpoint();

app.MapGet("/", [Authorize(Policy = "ReaderOrAdmin")] () => "Hello World!");
app.Run();
