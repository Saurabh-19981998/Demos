using _EventsPractical_Demo.Models;

namespace _EventsPractical_Demo.Services
{
    public class LoggerService
    {
        // Event handler can also be a lambda directly if unsubscription isn't critical
        // but storing it in a field is safer for explicit unsubscription.
        private readonly EventHandler<OrderProcess> _orderProcessedHandler;

        public LoggerService()
        {
            _orderProcessedHandler = (sender, e) => HandleOrderProcessed(sender, e);
        }

        public void Subscribe(OrderProcessorService orderProcessor)
        {
            orderProcessor.OrderProcessed += _orderProcessedHandler;
            Console.WriteLine("[LoggerService] Subscribed to OrderProcessed event.");
        }

        public void Unsubscribe(OrderProcessorService orderProcessor)
        {
            orderProcessor.OrderProcessed -= _orderProcessedHandler;
            Console.WriteLine("[LoggerService] Unsubscribed from OrderProcessed event.");
        }

        private void HandleOrderProcessed(object? sender, OrderProcess e)
        {
            Console.WriteLine($"[LoggerService] Logged: Order ID {e.OrderId} processed at {e.ProcessedDateTime}.");
            // Simulate writing to a file or database
            Thread.Sleep(50);
        }
    }
}
