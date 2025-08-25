using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Mail;

namespace CleanSync.Identity.Application.Services
{

    public class OtpService
    {
        private readonly ConcurrentDictionary<string, (string OtpCode, DateTime Expiry)> _otpStore = new();

        private readonly IConfiguration _config;

        public OtpService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateAndSendOtp(string email)
        {
            var otpCode = new Random().Next(100000, 999999).ToString();

            _otpStore[email] = (otpCode, DateTime.UtcNow.AddMinutes(5));

            SendOtpEmail(email, otpCode);

            return otpCode;
        }

        public bool ValidateOtp(string email, string otpCode)
        {
            if (_otpStore.TryGetValue(email, out var otpInfo))
            {
                if (otpInfo.OtpCode == otpCode && otpInfo.Expiry > DateTime.UtcNow)
                {
                    _otpStore.TryRemove(email, out _);
                    return true;
                }
            }
            return false;
        }

        private void SendOtpEmail(string toEmail, string otpCode)
        {
            try
            {
                var fromEmail = _config["EmailSettings:FromEmail"];
                var appPassword = _config["EmailSettings:AppPassword"];

                Console.WriteLine($"📧 Sending OTP to: {toEmail} from {fromEmail}");

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(fromEmail, appPassword),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = "Your OTP Code",
                    Body = $"Welcome to CleanSyncPro. Your OTP code is: {otpCode}",
                    IsBodyHtml = false,
                };

                mailMessage.To.Add(toEmail);

                smtpClient.Send(mailMessage);

                Console.WriteLine("✅ OTP email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error sending OTP email: {ex.Message}");
            }
        }
    
}

}
