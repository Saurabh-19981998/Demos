using _EventsPractical_Demo.Models;

namespace _EventsPractical_Demo.Services
{
    public class NotificationService
    {
        private EventHandler<OrderProcess>? _orderProcessedHandler; // Store delegate for unsubscription

        public NotificationService()
        {
            // Initialize the delegate to a method
            _orderProcessedHandler = (sender, e) => HandleOrderProcessed(sender, e);
        }

        // Method to subscribe to an OrderProcessorService's event
        public void Subscribe(OrderProcessorService orderProcessor)
        {
            if (_orderProcessedHandler != null)
            {
                orderProcessor.OrderProcessed += _orderProcessedHandler;
                Console.WriteLine("[NotificationService] Subscribed to OrderProcessed event.");
            }
        }

        // Method to unsubscribe from an OrderProcessorService's event
        public void Unsubscribe(OrderProcessorService orderProcessor)
        {
            if (_orderProcessedHandler != null)
            {
                orderProcessor.OrderProcessed -= _orderProcessedHandler;
                Console.WriteLine("[NotificationService] Unsubscribed from OrderProcessed event.");
            }
        }

        // The actual event handler logic
        private void HandleOrderProcessed(object? sender, OrderProcess e)
        {
            Console.WriteLine($"[NotificationService] Sending notification for Order ID: {e.OrderId}");
            Console.WriteLine($"  - To: {e.CustomerEmail}");
            Console.WriteLine($"  - Subject: Your Order #{e.OrderId} is Processed!");
            Console.WriteLine($"  - Message: Amount {e.TotalAmount:C} processed at {e.ProcessedDateTime}.");
            // Simulate sending email/SMS
            Thread.Sleep(100);
        }
    }
}
