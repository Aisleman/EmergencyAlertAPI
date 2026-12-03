namespace EmergencyAlertAPI.DTOs.NotificationLog;

public class NotificationLogResponseDto
{
    public int Id { get; set; }
    public int EmergencyAlertId { get; set; }
    public int TrustedContactId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}