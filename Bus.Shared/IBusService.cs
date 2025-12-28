using RabbitMQ.Client;

namespace RabbitMQApp.API.Services
{
    public interface IBusService
    {
        Task PublishWithNoAck<T>(T message) where T : Bus.Shared.Events.BaseEvent;
        Task<IChannel> CreateChannel();

   
    }
}
