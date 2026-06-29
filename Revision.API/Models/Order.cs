namespace Revision.API.Models
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty; //TODO: "pending", "shipped", or "delivered".
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public User User { get; set; } = null!;
        public ICollection<OrderItems>? OrderItems { get; set; }
    }
}
