namespace YojanaSetu.API.Contracts;

public sealed class RegisterDeviceTokenRequest
{
    public Guid UserId { get; init; }
    public string Token { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
}