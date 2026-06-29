using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    // For admins updating order status
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; }   // "Pending", "Processing", "Shipped", "Delivered", "Cancelled"
    }
}
