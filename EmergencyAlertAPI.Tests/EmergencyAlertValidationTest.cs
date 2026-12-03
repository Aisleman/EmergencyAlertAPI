using System.ComponentModel.DataAnnotations;
using EmergencyAlertAPI.DTOs.EmergencyAlert;
using Xunit;

namespace EmergencyAlertAPI.Tests;

public class EmergencyAlertValidationTests
{
    private static bool IsValid(EmergencyAlertCreateDto dto)
    {
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );
    }

    [Fact]
    public void ValidAlert_ShouldPassValidation()
    {
        var dto = new EmergencyAlertCreateDto
        {
            Description = "Medical emergency requiring assistance",
            Severity = "High"
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void ShortDescription_ShouldFailValidation()
    {
        var dto = new EmergencyAlertCreateDto
        {
            Description = "Help",
            Severity = "High"
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void InvalidSeverity_ShouldFailValidation()
    {
        var dto = new EmergencyAlertCreateDto
        {
            Description = "Medical emergency requiring assistance",
            Severity = "Extreme"
        };

        Assert.False(IsValid(dto));
    }

    [Theory]
    [InlineData("Low")]
    [InlineData("Medium")]
    [InlineData("High")]
    [InlineData("Critical")]
    public void SupportedSeverity_ShouldPassValidation(string severity)
    {
        var dto = new EmergencyAlertCreateDto
        {
            Description = "Emergency assistance is required",
            Severity = severity
        };

        Assert.True(IsValid(dto));
    }
}