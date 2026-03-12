namespace YojanaSetu.Mobile.Services.Api;

public interface IApiBaseUrlResolver
{
    Task<string> ResolveBaseUrlAsync();
}
