
using Bus.Shared.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQApp.API.Services;
using System.Text.Json;

namespace RabbitMQApp.API.Consumers
{

    // Singleton > Scoped > Transient
    public class UserCreatedEventConsumer2(IBusService busService) : BackgroundService
    {
        private IChannel? _channel;
        public override async Task StartAsync(CancellationToken cancellationToken)
        {

            _channel = await busService.CreateChannel();

            await _channel!.QueueDeclareAsync(queue: "api-user.created.event-queue-2", durable: true, exclusive: true, autoDelete: false, arguments: null, cancellationToken: cancellationToken);


            await _channel.QueueBindAsync(queue: "api-user.created.event-queue-2", exchange: "user.created.event-exchange", routingKey: string.Empty, arguments: null, cancellationToken: cancellationToken);


            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            
            await _channel!.DisposeAsync();
            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            
            var consumer = new AsyncEventingBasicConsumer(_channel!);

            consumer.ReceivedAsync += Consumer_ReceivedAsync;

            await _channel!.BasicConsumeAsync(queue: "api-user.created.event-queue-2", autoAck: true, consumerTag: "user.created.event-consumer.tag",consumer: consumer, cancellationToken: stoppingToken);


            //push ( rabbbitMQ)
            //pull (Kafka,Redis)
        }

        private  Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs @event)
        {
            string eventAsJsonString = System.Text.Encoding.UTF8.GetString(@event.Body.ToArray());


            var userCreatedEvent = JsonSerializer.Deserialize<UserCreatedEvent>(eventAsJsonString);
            Console.WriteLine($"User Created Event Consumed in API Service 2: {userCreatedEvent?.UserName} - {userCreatedEvent?.Email}");
            return Task.CompletedTask;
        }
    }
}
