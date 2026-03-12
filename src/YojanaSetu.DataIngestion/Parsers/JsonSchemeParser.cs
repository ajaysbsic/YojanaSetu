using System.Text.Json;

namespace YojanaSetu.DataIngestion.Parsers;

public sealed class JsonSchemeParser
{
    public List<SchemeSourceDto> ParseDataGovRecords(JsonDocument document, string sourceUrl)
    {
        if (!document.RootElement.TryGetProperty("records", out var records) || records.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var schemes = new List<SchemeSourceDto>();
        foreach (var record in records.EnumerateArray())
        {
            if (record.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var name = GetString(record, "scheme_name", "scheme", "title", "name");
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            schemes.Add(new SchemeSourceDto
            {
                NameEnglish = name,
                Description = GetString(record, "description", "summary", "details"),
                Eligibility = GetString(record, "eligibility"),
                Benefits = GetString(record, "benefits", "benefit"),
                Category = GetString(record, "category", "beneficiary_category", defaultValue: "All"),
                State = GetString(record, "state", "state_name", defaultValue: "All"),
                Ministry = GetString(record, "ministry", "department", defaultValue: "Unknown"),
                ApplyUrl = GetString(record, "apply_url", "url", "link", defaultValue: sourceUrl),
                SourceUrl = sourceUrl,
                Source = "DataGov",
                ExternalId = GetString(record, "id", "scheme_id"),
                IsVerified = true
            });
        }

        return schemes;
    }

    private static string GetString(JsonElement element, string primary, string? secondary = null, string? tertiary = null, string defaultValue = "")
    {
        var keys = new[] { primary, secondary, tertiary }
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Select(key => key!)
            .ToArray();

        foreach (var key in keys)
        {
            if (element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
            {
                var text = value.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return defaultValue;
    }
}
