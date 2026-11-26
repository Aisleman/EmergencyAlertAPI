namespace EmergencyAlertAPI.Models;

public class EmergencyAlert
{
    public int Id { get; set; }
    
    public int UserId { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Severity { get; set; } = "Medium";
    
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null;
    
    public ICollection<NotificationLog> NotificationLogs { get; set; }
        = new List<NotificationLog>();
}