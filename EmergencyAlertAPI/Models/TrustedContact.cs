namespace EmergencyAlertAPI.Models;

public class TrustedContact
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string PhoneNumber { get; set; } = string.Empty;
    
    public string Email { get; set; }
    
    public User User { get; set; } = null!;
    
    public ICollection<NotificationLog> NotificationLogs { get; set; }
        = new List<NotificationLog>();
}