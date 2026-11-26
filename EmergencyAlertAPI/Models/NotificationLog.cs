namespace EmergencyAlertAPI.Models;

public class NotificationLog
{
    public int Id { get; set; }
    
    public int EmergencyAlertId { get; set; }
    
    public int TrustedContactId { get; set; }

    public string Status { get; set; } = "Pending";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public EmergencyAlert EmergencyAlert { get; set; } = null!;
    
    public TrustedContact TrustedContact { get; set; } = null!;
}