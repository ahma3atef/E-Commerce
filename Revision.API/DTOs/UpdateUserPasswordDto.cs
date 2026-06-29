using System.ComponentModel.DataAnnotations;

namespace Revision.API.DTOs
{
    public class UpdateUserPasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; }

        [Required, MinLength(8)]
        public string NewPassword { get; set; }

        [Required, Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string ConfirmNewPassword { get; set; }
    }
}
