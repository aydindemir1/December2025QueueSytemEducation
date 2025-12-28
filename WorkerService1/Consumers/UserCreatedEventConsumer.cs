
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

            _channel = await busService.CreateChannel();

            await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 4, global: true,cancellationToken );

            var exchangeName = RabbitMqBusService.GetExchangeName<UserCreatedEvent>();

            await _channel!.ExchangeDeclareAsync(
    exchange: exchangeName,
    type: ExchangeType.Fanout,
    durable: true,
    autoDelete: false,
    arguments: null,
    cancellationToken: cancellationToken);

            await _channel!.QueueDeclareAsync(queue: "worker-service-1.event-queue", durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: cancellationToken);


            await _channel.QueueBindAsync(queue: "worker-service-1.event-queue", exchange: exchangeName, routingKey: string.Empty, arguments: null, cancellationToken: cancellationToken);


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

            await _channel!.BasicConsumeAsync(queue: "worker-service-1.event-queue", autoAck: false, consumerTag: "user.created.event-consumer.tag",consumer: consumer, cancellationToken: stoppingToken);


            //push ( rabbbitMQ)
            //pull (Kafka,Redis)
        }

        private async  Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs args)
        {
            try
            {
                string eventAsJsonString = System.Text.Encoding.UTF8.GetString(args.Body.ToArray());


                UserCreatedEvent? userCreatedEvent = JsonSerializer.Deserialize<UserCreatedEvent>(eventAsJsonString);
                Console.WriteLine($"Worker Service 1: {userCreatedEvent?.UserId} - {userCreatedEvent?.Email}");

                await _channel!.BasicAckAsync(args.DeliveryTag, true);

            }
            catch (Exception)
            {

                await _channel!.BasicRejectAsync(args.DeliveryTag, true);
            }

        }
    }
}
