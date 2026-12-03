using System.ComponentModel.DataAnnotations;

namespace EmergencyAlertAPI.DTOs.AlertConfiguration;

public class AlertConfigurationCreateDto
{
    public bool NotificationsEnabled { get; set; }
    
    [Required]
    [RegularExpression("^(Low|Medium|High|Critical)$")]
    public string DefaultSeverity { get; set; } = "Medium";
}