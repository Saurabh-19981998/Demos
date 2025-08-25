namespace _21_OrderService_MicroServices.Models
{
    public class Order
    {
        public Guid Id { get; set; } // Unique ID for the order
        public int ProductId { get; set; }
        public string ProductName { get; set; } // Denormalized from Product Service
        public decimal PriceAtOrder { get; set; } // Denormalized
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } // E.g., "Pending", "Confirmed", "Shipped"
    }
}
