using System.ComponentModel.DataAnnotations;

namespace CleanSync.Identity.Application.DTOs.Request
{
    /// <summary>
    /// DTO used for login requests.
    /// Carries the user's email and password from the frontend to the backend.
    /// </summary>
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
