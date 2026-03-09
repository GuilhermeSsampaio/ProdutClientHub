namespace ProductClientHub.API.Entities
{
    public class Product
    {
        public Guid Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public decimal Price;
        public string ClientId { get; set; } = string.Empty;

    }
}
