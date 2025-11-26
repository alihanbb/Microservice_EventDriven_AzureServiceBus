using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Shared.Event;

namespace MicroserviceRedisStream.Function.Functions
{
    public class EmailSentFunction
    {
        private readonly ILogger<EmailSentFunction> _logger;

        public EmailSentFunction(ILogger<EmailSentFunction> logger)
        {
            _logger = logger;
        }

        [Function(nameof(EmailSentFunction))]
        public void Run([ServiceBusTrigger("Shared.Event:EmailSentEvent", "email-sent-logger", Connection = "AzureServiceBus")] string mySbMsg)
        {
            try
            {
                var emailEvent = JsonSerializer.Deserialize<EmailSentEvent>(mySbMsg);
                if (emailEvent != null)
                {
                    _logger.LogInformation($"Email Sent Event Received: ID={emailEvent.Id}, Recipient={emailEvent.RecipientEmail}, Success={emailEvent.Success}");
                }
                else
                {
                    _logger.LogWarning("Received null EmailSentEvent.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing EmailSentEvent.");
            }
        }
    }
}
