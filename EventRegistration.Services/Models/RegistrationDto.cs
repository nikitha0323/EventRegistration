using System;

namespace EventRegistration.Services.Models
{
    public class RegistrationDto
    {
        public int AttendeeId { get; set; }

        public int EventId { get; set; }

        public DateTime RegistrationDate { get; set; }
    }

    public class RegistrationRequest
    {
        public int AttendeeId { get; set; }

        public int EventId { get; set; }
    }
}