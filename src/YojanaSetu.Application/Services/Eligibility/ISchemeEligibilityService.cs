using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Services.Eligibility;

public interface ISchemeEligibilityService
{
    List<EligibleSchemeResult> Evaluate(UserProfile userProfile, IEnumerable<Scheme> schemes);
    bool IsEligible(Scheme scheme, UserProfile userProfile);
}
