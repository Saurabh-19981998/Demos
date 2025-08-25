namespace _30_WebAPiConventionDemo.Models
{
    public class Contact
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Auto-generate ID
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
