namespace YojanaSetu.Domain.Entities;

public sealed class IngestionRunLog : BaseEntity
{
    public string Source { get; set; } = string.Empty;
    public string JobName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public bool IsSuccess { get; set; }
    public int FetchedCount { get; set; }
    public int InsertedCount { get; set; }
    public int UpdatedCount { get; set; }
    public int UnchangedCount { get; set; }
    public bool SchemaChanged { get; set; }
    public string? SchemaFingerprint { get; set; }
    public bool ContentDriftDetected { get; set; }
    public string? ContentDiffSummary { get; set; }
    public string? FailureReason { get; set; }
}