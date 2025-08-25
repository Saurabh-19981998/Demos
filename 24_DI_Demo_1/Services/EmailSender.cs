using _24_DI_Demo_1.Interfaces;

namespace _24_DI_Demo_1.Services
{
    public class EmailSender : IMessageSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public void SendMessage(string recipient, string message)
        {
            _logger.LogInformation($"Sending email to {recipient}: {message}");
        }
    }
}
