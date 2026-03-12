namespace YojanaSetu.Mobile.Models.Api;

public sealed class RegisterDeviceTokenRequest
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
}