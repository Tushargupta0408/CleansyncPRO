namespace CleanSync.Identity.Application.DTOs.Request
{
    public class OtpVerifyDto
    {
        /// <summary>
        /// The user's email used to match the OTP.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The OTP code the user received and is submitting.
        /// </summary>
        public string OtpCode { get; set; }
    }
}
