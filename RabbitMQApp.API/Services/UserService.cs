using Bus.Shared.Events;

namespace RabbitMQApp.API.Services
{
    public class UserService(IBusService busService)
    {

        public async Task CreateUser()
        {
            // Simulate user creation logic here (e.g., saving to a database)

            foreach (int i in Enumerable.Range(1, 10).ToList())
            {
                await busService.PublishWithNoAck(new UserCreatedEvent(i, "ahmet16", "ahmet16@outlook.com", "555 555 55 55"));
            }


        }
    }
}
