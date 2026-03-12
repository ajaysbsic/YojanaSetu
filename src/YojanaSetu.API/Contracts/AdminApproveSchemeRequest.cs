namespace YojanaSetu.API.Contracts;

public sealed class AdminApproveSchemeRequest
{
    public bool VerifyAllSources { get; init; } = true;
}