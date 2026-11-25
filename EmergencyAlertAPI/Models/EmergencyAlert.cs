namespace EmergencyAlertAPI.Models;

public class EmergencyAlert
{
    public int id { get; set; }
    
    public int UserId { get; set; }

    public string Description { get; set; }

    public string Severity { get; set; } = "Medium";
    
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null;
}