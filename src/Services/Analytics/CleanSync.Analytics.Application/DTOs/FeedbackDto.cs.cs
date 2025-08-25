using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanSync.Analytics.Application.DTOs
{
    public class FeedbackDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Rating { get; set; }   // 1–5
        public string Message { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}

