using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    // Update quantity of an existing cart item
    public class UpdateCartItemDto
    {
        [Required, Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}
