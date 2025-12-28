using Bus.Shared.Events;

namespace RabbitMQApp.API.Services
{
    public class UserService(IBusService busService)
    {

        public async Task CreateUser()
        {
            
          
            await busService.Publish(new UserCreatedEvent(1, "ahmet16", "ahmet16@outlook.com", "555 555 55 55"));
        }

    }
}
