namespace YojanaSetu.DataIngestion.Services;

public sealed class SchemeUpsertStats
{
    public int FetchedCount { get; init; }
    public int InsertedCount { get; init; }
    public int UpdatedCount { get; init; }
    public int UnchangedCount { get; init; }
}