namespace EventRegistration.Client.MVC.Models
{
    public class SettingsViewModel
    {
        public List<EventTypeDto> EventTypes { get; set; } = new();
        public List<AppConfigurationDto> Configurations { get; set; } = new();

        public EventTypeDto? SelectedType { get; set; }
        public AppConfigurationDto? SelectedConfiguration { get; set; }
    }
}