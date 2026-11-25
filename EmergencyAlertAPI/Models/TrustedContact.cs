namespace EmergencyAlertAPI.Models;

public class TrustedContact
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public String Name { get; set; }
    
    public string PhoneNumber { get; set; }
    
    public string Email { get; set; }
    
    public User User { get; set; }
}