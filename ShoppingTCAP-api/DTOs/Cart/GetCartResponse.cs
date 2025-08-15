namespace ShoppingTCAP_api.DTOs.Cart
{
    public class GetCartResponse
    {
        public int id { get; set; }
        public int productId { get; set; }
        public string productName { get; set; }
        public string unit { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
    }
}
