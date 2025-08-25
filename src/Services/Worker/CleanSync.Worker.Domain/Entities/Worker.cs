using System;
using System.Collections.Generic;

namespace CleanSync.Worker.Domain.Entities
{
    public class Workers
    {
        public string UserId { get; set; } = string.Empty;
        
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        public string? PhoneNumber { get; set; }
       
       
    }
}