namespace Revision.API.Models
{
    public class Product : BaseEntity
    {
        public int? CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }

        public Category? Category { get; set; }
        public ICollection<OrderItems>? OrderItems { get; set; }
        public ICollection<CartItems>? CartItems { get; set; }

    }
}