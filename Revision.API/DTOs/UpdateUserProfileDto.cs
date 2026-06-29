using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    public class UpdateUserProfileDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; }
    }
}
