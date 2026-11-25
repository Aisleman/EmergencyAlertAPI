namespace EmergencyAlertAPI.Models;

public class User
{
    public int id { get; set; }
    
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public string PasswordHash { get; set; }
    
    public ICollection<EmergencyAlert> EmergencyAlerts { get; set; } = new List<EmergencyAlert>();
}