using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AzureLearningAPI
{
    public class ServiceBusSenderService
    {
        private readonly string _queueName;
        private readonly string _connectionString;
        public ServiceBusSenderService(IConfiguration configuration)
        {
            _connectionString = configuration["ServiceBus:ServiceBusConnectionString"];
            _queueName = configuration["QueueConnection:QueueName"];
        }

        public async Task SendMessageAsync(List<User> users)
        {
            await using var client = new ServiceBusClient(_connectionString);
            ServiceBusSender sender = client.CreateSender(_queueName);

            var jsonMessage = JsonSerializer.Serialize(users);

            ServiceBusMessage message = new ServiceBusMessage(jsonMessage)
            {
                ContentType = "application/json"
            };

            await sender.SendMessageAsync(message);

            // Console.WriteLine("Message sent successfully!");
        }

    }
}
