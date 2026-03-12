namespace YojanaSetu.Application.Ingestion.Dtos;

public sealed class SchemeSourceDto
{
    public string NameEnglish { get; set; } = string.Empty;
    public string? NameHindi { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Eligibility { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Category { get; set; } = "All";
    public string State { get; set; } = "All";
    public string Ministry { get; set; } = "Unknown";
    public string ApplyUrl { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
    public bool IsVerified { get; set; }
}
