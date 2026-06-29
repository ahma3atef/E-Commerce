using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    // Add a product to the cart
    public class AddCartItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
