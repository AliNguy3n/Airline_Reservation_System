using System.ComponentModel.DataAnnotations;

namespace CLIENT.DTO.User
{
    public class AccountDTO
    {
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password must be at least {2} characters long.", MinimumLength = 2)]
        public string? Password { get; set; }
    }
}
