using Bus.Shared;
using Bus.Shared.Events;
using Bus.Shared.Options;
using Microsoft.Extensions.Options;
using RabbitMQApp.API.Consumers;
using RabbitMQApp.API.Services;

var builder = WebApplication.CreateBuilder(args);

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

builder.Services.AddSingleton<IBusService, RabbitMQBusService>(sp=>
{
      ServiceBusOption serviceBusOption = sp.GetRequiredService<ServiceBusOption>();
      var rabbitMqBus = new RabbitMQBusService(serviceBusOption);
      rabbitMqBus.Init().Wait();
      return rabbitMqBus;
});

builder.Services.AddHostedService<UserCreatedEventConsumer>();
builder.Services.AddHostedService<UserCreatedEventConsumer2>();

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
