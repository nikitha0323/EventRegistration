namespace EventRegistration.Services.Models
{
    public class Attendee
    {
        public int AttendeeId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}