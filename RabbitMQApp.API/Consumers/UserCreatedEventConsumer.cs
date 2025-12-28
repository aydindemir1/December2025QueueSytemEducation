
using Bus.Shared.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQApp.API.Services;
using System.Text.Json;

namespace RabbitMQApp.API.Consumers
{

    // Singleton > Scoped > Transient
    public class UserCreatedEventConsumer(IBusService busService) : BackgroundService
    {
        private IChannel? _channel;
        public override async Task StartAsync(CancellationToken cancellationToken)
        {

            var exchangeName = RabbitMqBusService.GetExchangeName<UserCreatedEvent>();


            _channel = await busService.CreateChannel();

            await _channel!.ExchangeDeclareAsync(
                exchange: exchangeName,
                type: ExchangeType.Fanout,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);


           

           

            await _channel!.QueueDeclareAsync(queue: "api-user.created.event-queue", durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: cancellationToken);


            await _channel.QueueBindAsync(queue: "api-user.created.event-queue", exchange: exchangeName, routingKey: string.Empty, arguments: null, cancellationToken: cancellationToken);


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

            await _channel!.BasicConsumeAsync(queue: "api-user.created.event-queue", autoAck: true, consumerTag: "worker-service-1-consumer.tag",consumer: consumer, cancellationToken: stoppingToken);


            //push ( rabbbitMQ)
            //pull (Kafka,Redis)
        }

        private  Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs @event)
        {
            string eventAsJsonString = System.Text.Encoding.UTF8.GetString(@event.Body.ToArray());


            var userCreatedEvent = JsonSerializer.Deserialize<UserCreatedEvent>(eventAsJsonString);
            Console.WriteLine($"User Created Event Consumed in API Service: {userCreatedEvent?.UserName} - {userCreatedEvent?.Email}");
            return Task.CompletedTask;
        }
    }
}
