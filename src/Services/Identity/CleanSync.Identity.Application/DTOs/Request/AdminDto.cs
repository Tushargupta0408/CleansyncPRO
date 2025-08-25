using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSync.Identity.Application.DTOs.Request
{
    public class AdminRegistrationDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        public bool IsSuperAdmin { get; set; } = false;
    }
}
