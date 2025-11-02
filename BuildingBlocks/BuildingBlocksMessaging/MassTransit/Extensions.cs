using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BuildingBlocksMessaging.MassTransit
{
    public static class Extensions
    {
        public static IServiceCollection AddMessageBrocker(this IServiceCollection services, IConfiguration configuration, Assembly? assembly = null)
        {
            services.AddMassTransit(config =>
            {
                config.SetKebabCaseEndpointNameFormatter();
                if(assembly != null)
                {
                    config.AddConsumers(assembly);
                }

                config.UsingRabbitMq((context, configurator) =>
                {
                    configurator.Host(new Uri(configuration["MessageBrocker:Host"]!), host =>
                    {
                        host.Username(configuration["MessageBrocker:UserName"]!);
                        host.Password(configuration["MessageBrocker:Password"]!);
                    });

                    configurator.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}
