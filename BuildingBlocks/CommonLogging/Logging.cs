using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Elasticsearch;

namespace CommonLogging
{
    public static class Logging
    {
        public static Action<HostBuilderContext, LoggerConfiguration> configureLogger =>
            (context, loggerConfiguration) =>
            {
                loggerConfiguration.MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Information)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .WriteTo.Console();

                var elasticUrl = context.Configuration.GetValue<string>("ElasticSearchConfiguration:Uri");
                if (!string.IsNullOrEmpty(elasticUrl))
                {

                    loggerConfiguration
                     .Enrich.FromLogContext()
                     .Enrich.WithMachineName()
                     .WriteTo.Console()
                     .WriteTo.Elasticsearch(
                       new ElasticsearchSinkOptions(
                           new Uri(elasticUrl))
                       {
                           IndexFormat = $"applogs-{context.HostingEnvironment.ApplicationName?.ToLower().Replace(".", "-")}-{context.HostingEnvironment.EnvironmentName?.ToLower().Replace(".", "")}-logs-{DateTime.UtcNow:yyyy-MM}",
                           AutoRegisterTemplate = true,
                           NumberOfShards = 2,
                           NumberOfReplicas = 1
                       }
                     )
                     .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName)
                     .Enrich.WithProperty("Application", context.HostingEnvironment.ApplicationName)
                     .ReadFrom.Configuration(context.Configuration);
                }

            };
    }
}
