namespace YojanaSetu.Application.Services.ProfileExtraction;

public interface IProfileExtractionService
{
    ExtractedProfile Extract(string freeTextProfile);
}