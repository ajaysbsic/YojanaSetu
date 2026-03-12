using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Services.Eligibility;

public sealed class SchemeEligibilityService : ISchemeEligibilityService
{
    private const int StateWeight = 30;
    private const int OccupationWeight = 30;
    private const int IncomeWeight = 20;
    private const int CategoryWeight = 20;

    public List<EligibleSchemeResult> Evaluate(UserProfile userProfile, IEnumerable<Scheme> schemes)
    {
        var results = new List<EligibleSchemeResult>();

        foreach (var scheme in schemes)
        {
            var (isEligible, score, reason) = EvaluateScheme(scheme, userProfile);
            if (!isEligible)
            {
                continue;
            }

            results.Add(new EligibleSchemeResult
            {
                SchemeId = scheme.Id,
                SchemeName = scheme.NameEnglish,
                MatchScore = score,
                WhyEligible = reason,
                ApplyUrl = scheme.ApplyUrl
            });
        }

        return results
            .OrderByDescending(x => x.MatchScore)
            .ThenBy(x => x.SchemeName)
            .ToList();
    }

    public bool IsEligible(Scheme scheme, UserProfile userProfile)
    {
        var (isEligible, _, _) = EvaluateScheme(scheme, userProfile);
        return isEligible;
    }

    private static (bool IsEligible, int Score, string Reason) EvaluateScheme(Scheme scheme, UserProfile user)
    {
        var userGender = string.IsNullOrWhiteSpace(user.Gender) ? "Any" : user.Gender.Trim();
        var schemeGender = string.IsNullOrWhiteSpace(scheme.Gender) ? "Any" : scheme.Gender.Trim();
        var userState = string.IsNullOrWhiteSpace(user.State) ? "All" : user.State.Trim();
        var schemeState = string.IsNullOrWhiteSpace(scheme.State) ? "All" : scheme.State.Trim();

        if (user.Age < scheme.MinAge || user.Age > scheme.MaxAge)
        {
            return (false, 0, string.Empty);
        }

        if (user.Income < scheme.MinIncome || user.Income > scheme.MaxIncome)
        {
            return (false, 0, string.Empty);
        }

        if (!string.Equals(userGender, "Any", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(schemeGender, "Any", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(schemeGender, userGender, StringComparison.OrdinalIgnoreCase))
        {
            return (false, 0, string.Empty);
        }

        if (scheme.IsFarmer && !user.IsFarmer)
        {
            return (false, 0, string.Empty);
        }

        if (scheme.IsStudent && !user.IsStudent)
        {
            return (false, 0, string.Empty);
        }

        if (scheme.IsBusinessOwner && !user.IsBusinessOwner)
        {
            return (false, 0, string.Empty);
        }

        if (scheme.IsDisabled && !user.IsDisabled)
        {
            return (false, 0, string.Empty);
        }

        var score = 0;
        var reasons = new List<string>();

        if (string.Equals(userState, "All", StringComparison.OrdinalIgnoreCase)
            || string.Equals(schemeState, "All", StringComparison.OrdinalIgnoreCase)
            || string.Equals(schemeState, userState, StringComparison.OrdinalIgnoreCase))
        {
            score += StateWeight;
            reasons.Add(string.Equals(schemeState, "All", StringComparison.OrdinalIgnoreCase)
                ? "Open for all states"
                : "State match");
        }
        else
        {
            return (false, 0, string.Empty);
        }

        if (IsOccupationMatch(scheme, user))
        {
            score += OccupationWeight;
            reasons.Add("Occupation match");
        }

        score += IncomeWeight;
        reasons.Add("Income in eligible range");

        if (string.Equals(scheme.Category, "All", StringComparison.OrdinalIgnoreCase)
            || string.Equals(scheme.Category, user.Category, StringComparison.OrdinalIgnoreCase))
        {
            score += CategoryWeight;
            reasons.Add(string.Equals(scheme.Category, "All", StringComparison.OrdinalIgnoreCase)
                ? "Open for all categories"
                : "Category match");
        }

        return (true, Math.Clamp(score, 0, 100), string.Join(" + ", reasons));
    }

    private static bool IsOccupationMatch(Scheme scheme, UserProfile user)
    {
        var occupation = user.Occupation.Trim();

        if (scheme.IsFarmer && user.IsFarmer)
        {
            return true;
        }

        if (scheme.IsStudent && user.IsStudent)
        {
            return true;
        }

        if (scheme.IsBusinessOwner && user.IsBusinessOwner)
        {
            return true;
        }

        if (scheme.IsDisabled && user.IsDisabled)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(occupation))
        {
            return !scheme.IsFarmer && !scheme.IsStudent && !scheme.IsBusinessOwner && !scheme.IsDisabled;
        }

        if (occupation.Contains("farmer", StringComparison.OrdinalIgnoreCase))
        {
            return user.IsFarmer;
        }

        if (occupation.Contains("student", StringComparison.OrdinalIgnoreCase))
        {
            return user.IsStudent;
        }

        if (occupation.Contains("business", StringComparison.OrdinalIgnoreCase)
            || occupation.Contains("entrepreneur", StringComparison.OrdinalIgnoreCase)
            || occupation.Contains("startup", StringComparison.OrdinalIgnoreCase))
        {
            return user.IsBusinessOwner;
        }

        return !scheme.IsFarmer && !scheme.IsStudent && !scheme.IsBusinessOwner && !scheme.IsDisabled;
    }
}
