namespace EmergencyAlertAPI.Models;

public class AlertConfiguration
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public bool NotificationsEnabled { get; set; } = true;
    
    public User User { get; set; } = null!;
}