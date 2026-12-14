using Application.Commands.SendMail;
using Application.Consumers.Compaigns;
using Application.Consumers.Users;
using Application.Interfaces.Contracts.Users;
using MassTransit;

namespace vohnisca_mail_service.Core.Extensions.Infrastructure;

public static class InfrastructureConfig
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<UserCreatedConsumer>();
            x.AddConsumer<InvitationCreatedConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.UseRawJsonDeserializer();
                
                cfg.Message<UserCreatedEvent>(m => m.SetEntityName("user-created"));
                cfg.Host("rabbitmq", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });
                cfg.ReceiveEndpoint("mail-service-user-created", e =>
                {
                    e.ConfigureConsumer<UserCreatedConsumer>(context);
                });
                cfg.ReceiveEndpoint("invitation-created", e =>
                {
                    e.UseMessageRetry(r => r.Intervals(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5)));
                    e.ConfigureConsumer<InvitationCreatedConsumer>(context);
                });
                cfg.ConfigureEndpoints(context);
            });
        });
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(SendMailCommand).Assembly);
        });

        services.AddLogging();
        return services;
    }
}