using System.Text.RegularExpressions;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.DataIngestion.Services;

public sealed class SchemeNormalizationService
{
    private const decimal MaxSupportedIncome = 9999999999999999.99m;

    private static readonly IReadOnlyDictionary<string, string> CategoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["all"] = "All",
        ["general"] = "General",
        ["obc"] = "OBC",
        ["sc"] = "SC",
        ["st"] = "ST",
        ["ews"] = "EWS",
        ["farmer"] = "Farmer",
        ["student"] = "Student",
        ["women"] = "Women",
        ["female"] = "Women",
        ["business"] = "Business",
        ["entrepreneur"] = "Business",
        ["health"] = "Healthcare",
        ["healthcare"] = "Healthcare",
        ["senior"] = "Senior Citizens",
        ["housing"] = "Housing"
    };

    public Scheme Normalize(SchemeSourceDto source)
    {
        var now = DateTime.UtcNow;
        var category = NormalizeCategory(source);
        var state = NormalizeState(source.State);

        return new Scheme
        {
            NameEnglish = NormalizeText(source.NameEnglish, 300),
            NameHindi = NormalizeOptionalText(source.NameHindi, 300),
            DescriptionEnglish = NormalizeText(source.Description),
            DescriptionHindi = null,
            BenefitsEnglish = NormalizeText(source.Benefits),
            BenefitsHindi = null,
            EligibilityEnglish = NormalizeText(source.Eligibility),
            EligibilityHindi = null,
            Ministry = NormalizeText(source.Ministry, 200),
            MinAge = 0,
            MaxAge = 120,
            MinIncome = 0,
            MaxIncome = MaxSupportedIncome,
            Gender = "Any",
            Category = category,
            IsFarmer = category.Equals("Farmer", StringComparison.OrdinalIgnoreCase),
            IsStudent = false,
            IsDisabled = false,
            IsBusinessOwner = false,
            State = state,
            ApplyUrl = NormalizeUrl(source.ApplyUrl, source.SourceUrl),
            CreatedAt = now,
            LastSyncedAt = now
        };
    }

    public SchemeSourceRecord NormalizeSourceRecord(SchemeSourceDto source, Guid schemeId)
    {
        return new SchemeSourceRecord
        {
            SchemeId = schemeId,
            Source = NormalizeText(source.Source, 100),
            SourceUrl = NormalizeUrl(source.SourceUrl, source.SourceUrl),
            SourceIdentifier = NormalizeOptionalText(source.ExternalId, 300),
            RawCategory = NormalizeOptionalText(source.Category, 100),
            RawState = NormalizeOptionalText(source.State, 100),
            RawMinistry = NormalizeOptionalText(source.Ministry, 200),
            LastSyncedAt = DateTime.UtcNow,
            IsVerified = source.IsVerified,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static string NormalizeCategory(SchemeSourceDto source)
    {
        var cleaned = NormalizeText(source.Category, 100).ToLowerInvariant();
        return CategoryMap.TryGetValue(cleaned, out var mapped)
            ? mapped
            : InferCategory(source);
    }

    private static string InferCategory(SchemeSourceDto source)
    {
        var haystack = $"{source.NameEnglish} {source.Description} {source.Benefits} {source.Eligibility}"
            .ToLowerInvariant();

        if (haystack.Contains("farmer") || haystack.Contains("agri") || haystack.Contains("kisan"))
        {
            return "Farmer";
        }

        if (haystack.Contains("student") || haystack.Contains("scholarship") || haystack.Contains("education"))
        {
            return "Student";
        }

        if (haystack.Contains("women") || haystack.Contains("woman") || haystack.Contains("female") || haystack.Contains("girl"))
        {
            return "Women";
        }

        if (haystack.Contains("business") || haystack.Contains("msme") || haystack.Contains("startup") || haystack.Contains("entrepreneur"))
        {
            return "Business";
        }

        if (haystack.Contains("health") || haystack.Contains("medical") || haystack.Contains("hospital"))
        {
            return "Healthcare";
        }

        if (haystack.Contains("housing") || haystack.Contains("home") || haystack.Contains("house"))
        {
            return "Housing";
        }

        if (haystack.Contains("senior") || haystack.Contains("elderly") || haystack.Contains("old age"))
        {
            return "Senior Citizens";
        }

        return "All";
    }

    private static string NormalizeState(string state)
    {
        var cleaned = NormalizeText(state, 100);
        return string.IsNullOrWhiteSpace(cleaned) ? "All" : cleaned;
    }

    private static string NormalizeText(string? text, int maxLength = 2000)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "Not specified";
        }

        var cleaned = Regex.Replace(text, "\\s+", " ").Trim();
        return cleaned.Length <= maxLength ? cleaned : cleaned[..maxLength];
    }

    private static string? NormalizeOptionalText(string? text, int maxLength = 2000)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var cleaned = Regex.Replace(text, "\\s+", " ").Trim();
        return cleaned.Length <= maxLength ? cleaned : cleaned[..maxLength];
    }

    private static string NormalizeUrl(string? applyUrl, string? fallback)
    {
        if (Uri.TryCreate(applyUrl, UriKind.Absolute, out var applyUri))
        {
            return applyUri.ToString();
        }

        if (Uri.TryCreate(fallback, UriKind.Absolute, out var fallbackUri))
        {
            return fallbackUri.ToString();
        }

        return "https://www.myscheme.gov.in";
    }
}
