namespace EventRegistration.Services.Models
{
    public class AppConfiguration
    {
        public int AppConfigurationId { get; set; }

        public string SettingName { get; set; } = string.Empty;

        public string SettingValue { get; set; } = string.Empty;
    }
}