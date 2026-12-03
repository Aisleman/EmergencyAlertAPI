using System.ComponentModel.DataAnnotations;

namespace EmergencyAlertAPI.DTOs.TrustedContact;

public class TrustedContactCreateDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress] public string Email { get; set; }
}