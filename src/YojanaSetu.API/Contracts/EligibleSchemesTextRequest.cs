namespace YojanaSetu.API.Contracts;

public sealed class EligibleSchemesTextRequest
{
    public Guid? UserId { get; init; }
    public string ProfileText { get; init; } = string.Empty;
}