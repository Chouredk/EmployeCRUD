using System.ComponentModel.DataAnnotations;

namespace EmployeCRUD.Models
{
    public class LoginModel
    {

        [Required]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
