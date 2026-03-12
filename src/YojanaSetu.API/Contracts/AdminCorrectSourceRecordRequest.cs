namespace YojanaSetu.API.Contracts;

public sealed class AdminCorrectSourceRecordRequest
{
    public string? RawCategory { get; init; }
    public string? RawState { get; init; }
    public string? RawMinistry { get; init; }
    public bool? IsVerified { get; init; }
}