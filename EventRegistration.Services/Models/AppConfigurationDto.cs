namespace EventRegistration.Services.Models
{
    public class AppConfigurationDto
    {
        public int AppConfigurationId { get; set; }

        public string SettingName { get; set; } = string.Empty;

        public string SettingValue { get; set; } = string.Empty;
    }
}