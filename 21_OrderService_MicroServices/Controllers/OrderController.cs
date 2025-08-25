using _21_OrderService_MicroServices.Clients;
using _21_OrderService_MicroServices.Models;
using _21_OrderService_MicroServices.Services;
using Microsoft.AspNetCore.Mvc;

namespace _21_OrderService_MicroServices.Controllers
{
    [ApiController]
    [Route("[controller]")] // Base route: /orders
    public class OrdersController : ControllerBase
    {
        private readonly OrderDataStore _orderDataStore;
        private readonly ProductApiClient _productApiClient; // To talk to Product Service

        public OrdersController(OrderDataStore orderDataStore, ProductApiClient productApiClient)
        {
            _orderDataStore = orderDataStore;
            _productApiClient = productApiClient;
        }

        // GET /orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _orderDataStore.GetAllOrdersAsync();
            return Ok(orders);
        }

        // POST /orders
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
        {
            // Step 1: Communicate with Product Service to get product details
            var product = await _productApiClient.GetProductByIdAsync(request.ProductId);

            if (product == null)
            {
                return NotFound($"Product with ID {request.ProductId} not found.");
            }

            if (product.Stock < request.Quantity)
            {
                return BadRequest($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}");
            }

            // Step 2: Create the order
            var newOrder = new Order
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                ProductName = product.Name,
                PriceAtOrder = product.Price,
                Quantity = request.Quantity,
                TotalAmount = product.Price * request.Quantity,
                OrderDate = DateTime.UtcNow,
                Status = "Pending" // Initial status
            };

            await _orderDataStore.AddOrderAsync(newOrder);

            return CreatedAtAction(nameof(GetOrders), new { id = newOrder.Id }, newOrder); // HTTP 201 Created
        }
    }
}
