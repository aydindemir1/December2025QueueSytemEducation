using Bus.Shared;
using Bus.Shared.Events;
using Bus.Shared.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RabbitMQApp.API.Consumers;
using RabbitMQApp.API.Repositories;
using RabbitMQApp.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.Configure<ServiceBusOption>(
    builder.Configuration.GetSection(nameof(ServiceBusOption)));



builder.Services.AddSingleton<ServiceBusOption>(sp =>
{
    IOptions<ServiceBusOption> optionsServiceBus = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ServiceBusOption>>();
    return optionsServiceBus.Value;
});

builder.Services.AddScoped<UserService>();

builder.Services.AddSingleton<IBusService, RabbitMqBusService>(sp=>
{
      ServiceBusOption serviceBusOption = sp.GetRequiredService<ServiceBusOption>();
      RabbitMqBusService rabbitMqBus = new RabbitMqBusService(serviceBusOption);
      rabbitMqBus.Init().Wait();
      rabbitMqBus.CreateChannel().Wait();
    return rabbitMqBus;
});

builder.Services.AddHostedService<UserCreatedEventConsumer>();
builder.Services.AddHostedService<UserCreatedEventOutboxConsumer>();
builder.Services.AddHostedService<UserCreatedEventInboxConsumer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/api/users", async  (UserService userService) =>
{
   await userService.CreateUser();

    return Results.Ok();
})
.WithName("create user");

app.Run();
