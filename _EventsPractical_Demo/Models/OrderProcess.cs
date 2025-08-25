namespace _EventsPractical_Demo.Models
{
    public class OrderProcess : EventArgs
    {
        public int OrderId { get; }
        public string CustomerEmail { get; }
        public decimal TotalAmount { get; }
        public DateTime ProcessedDateTime { get; }

        public OrderProcess(int orderId, string customerEmail, decimal totalAmount)
        {
            OrderId = orderId;
            CustomerEmail = customerEmail;
            TotalAmount = totalAmount;
            ProcessedDateTime = DateTime.Now;
        }
    }
}
