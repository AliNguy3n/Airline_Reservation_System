using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.User
{
    public class NewPasswordDTO
    {
        [Required(ErrorMessage = "New Password is required.")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Confirm Password is required.")]
        public string ConfirmPassword { get; set; }
    }
}
