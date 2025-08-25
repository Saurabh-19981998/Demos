using _EventsPractical_Demo.Models;

namespace _EventsPractical_Demo.Services
{
    // 1. Define the event handler delegate type (or use EventHandler<TEventArgs>)

    //public delegate void OrderProcessedEventHandler(object sender, OrderProcess e);
    public class OrderProcessorService
    {
        // 2. Declare the event using the 'event' keyword and the delegate type
        //    Using EventHandler<T> is standard and recommended.
        public event EventHandler<OrderProcess>? OrderProcessed;

        public void ProcessOrder(int orderId, string customerEmail, decimal amount)
        {
            Console.WriteLine($"[OrderProcessorService] Processing Order ID: {orderId} for {customerEmail}, Amount: {amount}");

            // Simulate some processing time
            Thread.Sleep(500);

            // 3. Raise the event using the null-conditional operator for safety
            Console.WriteLine($"[OrderProcessorService] Order ID: {orderId} processed. Raising OrderProcessed event.");
            OrderProcessed?.Invoke(this, new OrderProcess(orderId, customerEmail, amount));
            Console.WriteLine($"[OrderProcessorService] Event raising for Order ID: {orderId} completed.");
        }
    }
}
