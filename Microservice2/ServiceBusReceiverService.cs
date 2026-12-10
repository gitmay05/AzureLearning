using Azure.Identity;
using Azure.Messaging.ServiceBus;
using AzureLearningAPI;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace Microservice2
{
    public class ServiceBusReceiverService : BackgroundService
    {
        private readonly string _queueName;
        private readonly string _fullyQualifiedNamespace;
        private ServiceBusProcessor? _processor;

        public ServiceBusReceiverService(IConfiguration configuration)
        {
            _fullyQualifiedNamespace = configuration["AzureServiceBus:FullyQualifiedNamespace"]
                ?? throw new InvalidOperationException("Azure Service Bus namespace is not configured.");
            _queueName = configuration["QueueConnection:QueueName"]
                ?? throw new InvalidOperationException("Azure Service Bus queue name is not configured.");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var client = new ServiceBusClient(
                _fullyQualifiedNamespace,
                new DefaultAzureCredential());

            _processor = client.CreateProcessor(_queueName);

            _processor.ProcessMessageAsync += MessageHandler;
            _processor.ProcessErrorAsync += ErrorHandler;

            await _processor.StartProcessingAsync(stoppingToken);

            Console.WriteLine("Service Bus Listening...");

            // Keep service alive
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task MessageHandler(ProcessMessageEventArgs args)
        {
            try
            {
                string body = args.Message.Body.ToString();

                var users = JsonSerializer.Deserialize<List<User>>(body) ?? new List<User>();

                foreach (var user in users)
                {
                    Console.WriteLine($"Id: {user.Id}, Name: {user.Name}");
                }

                await args.CompleteMessageAsync(args.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            Console.WriteLine($"ServiceBus Error: {args.Exception.Message}");
            return Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_processor != null)
            {
                await _processor.StopProcessingAsync();
                await _processor.DisposeAsync();
            }
        }
    }
}
