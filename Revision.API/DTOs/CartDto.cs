namespace Revision.API.DTOs
{
    // Full cart response
    public class CartDto
    {
        public int Id { get; set; }
        public List<CartItemDto> Items { get; set; }
        public decimal GrandTotal { get; set; }   // sum of all item totals
        public int ItemCount { get; set; }         // total number of items
    }
}
