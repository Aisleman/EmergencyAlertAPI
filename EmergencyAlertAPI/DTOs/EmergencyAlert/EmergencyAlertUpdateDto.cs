using System.ComponentModel.DataAnnotations;

namespace EmergencyAlertAPI.DTOs.EmergencyAlert;

public class EmergencyAlertUpdateDto
{
    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        "^(Low|Medium|High|Critical)$",
        ErrorMessage = "Severity must be Low, Medium, High, or Critical."
    )]
    public string Severity { get; set; } = "Medium";

    [Required]
    [RegularExpression(
        "^(Active|Resolved)$",
        ErrorMessage = "Status must be Active or Resolved."
    )]
    public string Status { get; set; } = "Active";
}