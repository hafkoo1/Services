namespace Services.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Note { get; set; }
        public decimal Price { get; set; }
        public int Amount { get; set; }
        public int InStock { get; set; }
        public string Status { get; set; } = "New";
        public decimal Total => Price * Amount;
    }
}