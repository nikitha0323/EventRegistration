using System;

namespace EventRegistration.Client.MVC.Models
{
    public class EventDto
    {
        public int EventId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int EventTypeId { get; set; }

        public int VenueId { get; set; }
    }

    public class EventRequest
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int EventTypeId { get; set; }

        public int VenueId { get; set; }
    }
}