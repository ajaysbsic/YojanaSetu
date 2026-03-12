namespace YojanaSetu.API.Contracts;

public sealed class CreateUserRequest
{
    public string PhoneNumber { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
}
