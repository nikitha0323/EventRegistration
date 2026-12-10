namespace EventRegistration.Client.MVC.Models
{
    public class VenueDto
    {
        public int VenueId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
    }

    public class VenueRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
    }
}