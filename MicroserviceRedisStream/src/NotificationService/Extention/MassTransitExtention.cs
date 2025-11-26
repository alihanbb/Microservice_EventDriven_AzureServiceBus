using MassTransit;
using NotificationService.Consumer;

namespace NotificationService.Extention
{
    public static class MassTransitExtention
    {
        public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<PaymentSuccessConsumer>();
                x.AddConsumer<PointsNotificationConsumer>();
                x.AddConsumer<PaymentFailedConsumer>();

                x.UsingAzureServiceBus((context, cfg) =>
                {
                    cfg.Host(configuration.GetConnectionString("AzureServiceBus"));

                    cfg.ReceiveEndpoint("notification-service-group", e =>
                    {
                        e.ConfigureConsumer<PaymentSuccessConsumer>(context);
                        e.ConfigureConsumer<PointsNotificationConsumer>(context);
                        e.ConfigureConsumer<PaymentFailedConsumer>(context);
                        
                        e.UseMessageRetry(r =>
                          r.Incremental(
                              retryLimit: 5,
                              initialInterval: TimeSpan.FromSeconds(1),
                              intervalIncrement: TimeSpan.FromSeconds(2)
                          )
                        );
                    });
                    cfg.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}
