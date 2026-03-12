namespace YojanaSetu.Domain.Entities;

public sealed class SchemeSourceRecord : BaseEntity
{
    public Guid SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;

    public string Source { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string? SourceIdentifier { get; set; }

    public string? RawCategory { get; set; }
    public string? RawState { get; set; }
    public string? RawMinistry { get; set; }

    public DateTime LastSyncedAt { get; set; }
    public bool IsVerified { get; set; }
}
