namespace EmergencyAlertAPI.DTOs.AlertConfiguration;

public class AlertConfigurationResponseDto
{
    public int Id { get; set; }

    public bool NotificationsEnabled { get; set; }

    public string DefaultSeverity { get; set; } = string.Empty;
}