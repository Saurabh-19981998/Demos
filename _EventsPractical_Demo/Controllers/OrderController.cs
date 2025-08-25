using _EventsPractical_Demo.Services;
using Microsoft.AspNetCore.Mvc;

namespace _EventsPractical_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderProcessorService _orderProcessor;

        public OrdersController(OrderProcessorService orderProcessor)
        {
            _orderProcessor = orderProcessor;
        }

        [HttpPost("process")]
        public IActionResult ProcessOrder(int orderId, string customerEmail, decimal amount)
        {
            Console.WriteLine($"[OrdersController] Received request to process order {orderId}.");
            _orderProcessor.ProcessOrder(orderId, customerEmail, amount);
            Console.WriteLine($"[OrdersController] Order processing initiated for {orderId}. Response sent.");
            return Accepted($"Order {orderId} processing initiated.");
        }

        // Example of how to unsubscribe (less common in API, more in UI)
        [HttpPost("unsubscribe-logger")]
        public IActionResult UnsubscribeLogger([FromServices] LoggerService loggerService)
        {
            // In a real app, you'd need a way to pass the OrderProcessorService instance
            // For simplicity, we'll get a new instance here, but ideally you'd manage
            // the lifetime of the OrderProcessorService if it's not a singleton.
            // Since OrderProcessorService is singleton, this will work.
            var orderProcessor = HttpContext.RequestServices.GetRequiredService<OrderProcessorService>();
            loggerService.Unsubscribe(orderProcessor);
            return Ok("Logger Service unsubscribed.");
        }

        public ActionResult<string> m1()
        {
            return "";
        }
    }
}
