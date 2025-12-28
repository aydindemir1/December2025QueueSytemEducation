using Bus.Shared.Options;
using Microsoft.Extensions.Options;
using RabbitMQApp.API.Consumers;
using RabbitMQApp.API.Services;


var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<UserCreatedEventConsumer>();

builder.Services.Configure<ServiceBusOption>(
    builder.Configuration.GetSection(nameof(ServiceBusOption)));


builder.Services.AddSingleton<ServiceBusOption>(sp =>
{
    IOptions<ServiceBusOption> optionsServiceBus = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ServiceBusOption>>();
    return optionsServiceBus.Value;
});

builder.Services.AddSingleton<IBusService, RabbitMqBusService>(sp =>
{
    ServiceBusOption serviceBusOption = sp.GetRequiredService<ServiceBusOption>();
    var rabbitMqBus = new RabbitMqBusService(serviceBusOption);
    rabbitMqBus.Init().Wait();
    rabbitMqBus.CreateChannel().Wait();
    return rabbitMqBus;
});





var host = builder.Build();
host.Run();
