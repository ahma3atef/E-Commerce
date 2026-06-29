using Revision.API.Enums;

namespace Revision.API.Models
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Customer;

        public Cart? Cart { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}