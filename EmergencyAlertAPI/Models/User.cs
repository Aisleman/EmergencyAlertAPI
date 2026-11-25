namespace EmergencyAlertAPI.Models;

public class User
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty; 
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public AlertConfiguration? AlertConfiguration { get; set; }
    
    public ICollection<EmergencyAlert> EmergencyAlerts { get; set; } = new List<EmergencyAlert>();
    
    public ICollection<TrustedContact> TrustedContacts { get; set; } = new List<TrustedContact>();
}