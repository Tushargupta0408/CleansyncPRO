namespace CleanSync.Identity.Application.DTOs.Response
{
    /// <summary>
    /// DTO returned to the client after successful login.
    /// Contains the generated JWT token and basic user info.
    /// </summary>
    public class TokenResponseDto
    {
        /// <summary>
        /// The generated JWT access token for the user.
        /// Used for authentication in future API calls.
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>
        /// Token validity in seconds (e.g. 3600 = 1 hour).
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// The full name or display name of the logged-in user.
        /// </summary>
        public string UserName { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
    }
}
