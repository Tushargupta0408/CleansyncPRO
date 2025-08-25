using System.ComponentModel.DataAnnotations;



namespace CleanSync.Identity.Application.DTOs.Request
{
    public class ChangePasswordDto
    {
        [Required]
        public string? OldPassword { get; set; }

        [Required]
        public string? NewPassword { get; set; }

        [Required]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string? ConfirmNewPassword { get; set; }
    }
}

