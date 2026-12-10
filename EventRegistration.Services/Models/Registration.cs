using System;

namespace EventRegistration.Services.Models
{
    public class Registration
    {
        public int AttendeeId { get; set; }

        public int EventId { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    }
}