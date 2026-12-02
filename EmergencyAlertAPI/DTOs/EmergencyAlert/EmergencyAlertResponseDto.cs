namespace EmergencyAlertAPI.DTOs.EmergencyAlert;

public class EmergencyAlertResponseDto
{
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}