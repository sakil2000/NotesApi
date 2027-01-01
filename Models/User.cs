using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class User : BaseAuditEntity
    {
        [Required(ErrorMessage = "First name is Required.")]
        [StringLength(50, ErrorMessage = "First Name cannot exceed greater than 50 characters.")]
        public string FirstName { get; set; } = string.Empty;


        [Required(ErrorMessage = "last name is Required")]
        [StringLength(50, ErrorMessage = "Last Name cannot exceed greater than 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is Required")]
        [EmailAddress(ErrorMessage = "Enter a Valid Email Address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed greater than 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    
    }

}
