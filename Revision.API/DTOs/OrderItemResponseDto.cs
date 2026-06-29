namespace Revision.API.DTOs
{
    public class OrderItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }      // price snapshot at order time
        public decimal TotalPrice { get; set; }
    }
}
