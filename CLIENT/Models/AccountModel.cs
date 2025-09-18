using System.ComponentModel.DataAnnotations;

namespace CLIENT.Models
{
    public class AccountModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password must be at least {2} characters long.", MinimumLength = 2)]
        public string Password { get; set; }

        public string Verifylink { get; set; }
        public string Role { get; set; }
        public int? PassengerId;
        public bool Status { get; set; }
       
    }
}
