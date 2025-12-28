using Bus.Shared.Events;
using Bus.Shared.Options;
using RabbitMQ.Client;
using System.Text.Json;

namespace RabbitMQApp.API.Services
{
    public class RabbitMQBusService(ServiceBusOption busOption):IBusService
    {
        private IConnection? _connection;
       

        public async Task Init()
        {
            var connectionFactory = new ConnectionFactory
            {
                Uri = new Uri(busOption.RabbitMQConnectionString)
            };

           _connection = await connectionFactory.CreateConnectionAsync();

           IChannel channel = await _connection!.CreateChannelAsync();


            await channel.ExchangeDeclareAsync(exchange: "user.created.event-exchange", type: ExchangeType.Fanout, durable: true, false, null);

            await channel.DisposeAsync();
        }
        public async Task Publish<T>(T message) where T : BaseEvent
        {
            IChannel channel = await _connection!.CreateChannelAsync();

            // type => json string => binary data

            var eventAsJsonData = JsonSerializer.Serialize(message);

            byte[] body = System.Text.Encoding.UTF8.GetBytes(eventAsJsonData);

            // create basic properties

            var properties = new BasicProperties
            {
                Persistent = true
            };



            await channel.BasicPublishAsync(exchange: "user.created.event-exchange", routingKey: string.Empty, mandatory : false, basicProperties: properties, body: body);

            await  channel.DisposeAsync();
        }

        public Task<IChannel> CreateChannel()
        {
            return _connection!.CreateChannelAsync();
        }
    }
}
