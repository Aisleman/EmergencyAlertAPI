
namespace EmergencyAlertAPI.Web.Services;

public class AuthSession
{
    public string? Token { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);

    public void Logout()
    {
        Token = null;
        Name = null;
        Email = null;
    }
}
