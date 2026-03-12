using System.Text.RegularExpressions;

namespace YojanaSetu.Application.Services.ProfileExtraction;

public sealed class RuleBasedProfileExtractionService : IProfileExtractionService
{
    private static readonly string[] KnownStates =
    [
        "Andhra Pradesh", "Bihar", "Delhi", "Gujarat", "Karnataka", "Maharashtra", "Rajasthan", "Tamil Nadu", "Uttar Pradesh"
    ];

    private static readonly string[] KnownCategories = ["General", "OBC", "SC", "ST", "EWS"];

    public ExtractedProfile Extract(string freeTextProfile)
    {
        var text = freeTextProfile?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return new ExtractedProfile();
        }

        var age = TryExtractInt(text, "age") ?? 0;
        var income = TryExtractIncome(text) ?? 0;
        var gender = ExtractGender(text);
        var occupation = ExtractOccupation(text);
        var state = ExtractKnownValue(text, KnownStates);
        var category = ExtractKnownValue(text, KnownCategories);

        return new ExtractedProfile
        {
            Age = age,
            Income = income,
            Gender = gender,
            Occupation = occupation,
            State = state,
            Category = category,
            IsFarmer = ContainsAny(text, "farmer", "kisan") ? true : null,
            IsStudent = ContainsAny(text, "student") ? true : null,
            IsDisabled = ContainsAny(text, "disabled", "divyang", "disability") ? true : null,
            IsBusinessOwner = ContainsAny(text, "business", "shop", "enterprise", "self-employed") ? true : null
        };
    }

    private static int? TryExtractInt(string text, string label)
    {
        var pattern = $"{label}\\s*[:=]?\\s*(\\d{{1,3}})";
        var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
        if (match.Success && int.TryParse(match.Groups[1].Value, out var value))
        {
            return value;
        }

        return null;
    }

    private static decimal? TryExtractIncome(string text)
    {
        var match = Regex.Match(text, "(?:income|annual income|salary)\\s*[:=]?\\s*([0-9,]{3,15})", RegexOptions.IgnoreCase);
        if (match.Success)
        {
            var cleaned = match.Groups[1].Value.Replace(",", string.Empty);
            if (decimal.TryParse(cleaned, out var value))
            {
                return value;
            }
        }

        return null;
    }

    private static string ExtractGender(string text)
    {
        if (ContainsAny(text, "female", "woman", "women"))
        {
            return "Female";
        }

        if (ContainsAny(text, "male", "man", "men"))
        {
            return "Male";
        }

        return string.Empty;
    }

    private static string ExtractOccupation(string text)
    {
        if (ContainsAny(text, "farmer", "kisan"))
        {
            return "Farmer";
        }

        if (ContainsAny(text, "student"))
        {
            return "Student";
        }

        if (ContainsAny(text, "business", "self-employed", "shop"))
        {
            return "Business Owner";
        }

        return string.Empty;
    }

    private static string ExtractKnownValue(string text, IEnumerable<string> candidates)
    {
        foreach (var candidate in candidates)
        {
            if (text.Contains(candidate, StringComparison.OrdinalIgnoreCase))
            {
                return candidate;
            }
        }

        return string.Empty;
    }

    private static bool ContainsAny(string text, params string[] tokens)
    {
        return tokens.Any(token => text.Contains(token, StringComparison.OrdinalIgnoreCase));
    }
}