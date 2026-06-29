using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    public class UpdateCategoryDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
