using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.Registration_Login
{
    public class RegistrationDto
    {
        [Required(ErrorMessage = "First name is Required.")]
        [StringLength(50, ErrorMessage = "First Name cannot exceed greater than 50 characters.")]
        [RegularExpression(@"^[a-zA-Z]+$",ErrorMessage ="First Name should contain only letters")]
        public string FirstName { get; set; } = string.Empty;


        [Required(ErrorMessage = "last name is Required")]
        [StringLength(50, ErrorMessage = "Last  Name cannot exceed greater than 50 characters.")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last Name should contain only letters")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is Required")]
        [EmailAddress(ErrorMessage = "Enter a Valid Email Address")]
        [StringLength(100, ErrorMessage = "First Name cannot exceed greater than 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
         ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$",
         ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; } = string.Empty;
    }
}
