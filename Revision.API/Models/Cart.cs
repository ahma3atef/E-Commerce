namespace Revision.API.Models
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public ICollection<CartItems>? CartItems { get; set; }
    }
}
