using EmergencyAlertAPI.Models;
using EmergencyAlertAPI.Services;
using Xunit;

namespace EmergencyAlertAPI.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _passwordService = new();

    [Fact]
    public void HashPassword_ShouldNotStorePlainText()
    {
        // Arrange
        var user = new User();
        var password = "SecurePassword123!";

        // Act
        var hash = _passwordService.HashPassword(user, password);

        // Assert
        Assert.NotEqual(password, hash);
        Assert.False(string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    {
        // Arrange
        var user = new User();
        var password = "SecurePassword123!";

        user.PasswordHash = _passwordService.HashPassword(
            user, password);

        // Act
        var result = _passwordService.VerifyPassword(
            user, password);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var user = new User();

        user.PasswordHash = _passwordService.HashPassword(
            user, "CorrectPassword123!");

        // Act
        var result = _passwordService.VerifyPassword(
            user, "WrongPassword123!");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HashPassword_SamePasswordProducesDifferentHashes()
    {
        // Arrange
        var user = new User();
        var password = "SecurePassword123!";

        // Act
        var firstHash = _passwordService.HashPassword(user, password);
        var secondHash = _passwordService.HashPassword(user, password);

        // Assert
        Assert.NotEqual(firstHash, secondHash);
    }
}