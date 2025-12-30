
using Bus.Shared.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQApp.API.Repositories;
using RabbitMQApp.API.Services;
using System.Text;
using System.Text.Json;

namespace RabbitMQApp.API.Consumers
{

    // Singleton > Scoped > Transient
    public class UserCreatedEventConsumer(IBusService busService, IServiceProvider serviceProvider) : BackgroundService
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

        private async  Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs @event)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            //inbox pattern
            //Idempotency behavior


            if (!@event.BasicProperties.Headers!.TryGetValue("idempotency-key", out object? idemptencyKey))
                //throw new exception with no idempotency key
                throw new Exception("Idempotency key is missing in message headers.");

            var idempotencyKey = Guid.Parse(idemptencyKey!.ToString()!);

            string eventData = Encoding.UTF8.GetString(@event.Body.ToArray());

            bool hasIdempotency = dbContext.Idempotencies.Any(x =>
                x.Key == idempotencyKey && x.EventType == EventType.UserCreated);

            if (hasIdempotency)
            {
                await _channel!.BasicNackAsync(@event.DeliveryTag, true, false);
                return;
            }


            var inbox = new Inbox
            {
                EventType = EventType.UserCreated,
                CreatedAt = DateTime.UtcNow,
                EventData = eventData,
                IsProcess = false
            };

            await dbContext.Inboxes.AddAsync(inbox);

            await dbContext.Idempotencies.AddAsync(new Idempotency
            { Created = DateTime.UtcNow, EventType = EventType.UserCreated, Key = idempotencyKey });


            await dbContext.SaveChangesAsync();
            await _channel!.BasicAckAsync(@event.DeliveryTag, false);
        }
    }
}
