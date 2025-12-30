using Bus.Shared.Events;
using RabbitMQApp.API.Repositories;
using System.Text.Json;

namespace RabbitMQApp.API.Services
{
    public class UserService(IBusService busService, AppDbContext context)
    {

        public async Task CreateUser()
        {
            // Simulate user creation logic here (e.g., saving to a database)

            //  begin transaction
            //  Sql Server  User table
            //  Sql  Server Outbox Table(EventId, EventType, EventData, CreatedAt,ISend)
            //  end transaction



            // await busService.PublishWithNoAck(new UserCreatedEvent(1, "ahmet16", "ahmet16@outlook.com", "555 555 55 55"));

            await using var transaction = await context.Database.BeginTransactionAsync();

            var newUser = new User
            {
                UserName = "ahmet16",
                Email = "ahmet@outlook.com",
                Phone = "555 555 55 55"
            };

            await context.Users.AddAsync(newUser);
            await context.SaveChangesAsync();


            var userCreatedEvent =
                new UserCreatedEvent(newUser.Id, newUser.UserName, newUser.Email, newUser.Phone);

            var eventData = JsonSerializer.Serialize(userCreatedEvent);

            var outboxEvent = new OutBox
            {
                IdempotencyKey = Guid.CreateVersion7(),
                EventType = EventType.UserCreated,
                EventData = eventData,
                Created = DateTime.UtcNow,
                IsSent = false
            };

            await context.OutBoxes.AddAsync(outboxEvent);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

        }
    }
}
