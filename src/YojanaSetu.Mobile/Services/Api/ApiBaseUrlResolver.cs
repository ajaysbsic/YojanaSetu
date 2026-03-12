using System.Text.Json;
using YojanaSetu.Mobile.Configuration;

namespace YojanaSetu.Mobile.Services.Api;

public sealed class ApiBaseUrlResolver : IApiBaseUrlResolver
{
    private ApiOptions? _options;

    public async Task<string> ResolveBaseUrlAsync()
    {
        if (_options is null)
        {
            _options = await LoadOptionsAsync();
        }

        if (DeviceInfo.Platform == DevicePlatform.Android)
        {
            return _options.AndroidEmulatorBaseUrl;
        }

        if (DeviceInfo.Platform == DevicePlatform.iOS)
        {
            return _options.IosSimulatorBaseUrl;
        }

        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            return _options.WindowsBaseUrl;
        }

        return _options.DefaultBaseUrl;
    }

    private static async Task<ApiOptions> LoadOptionsAsync()
    {
        var fileName = "appsettings.json";
#if DEBUG
        fileName = "appsettings.Development.json";
#endif

        using var stream = await FileSystem.OpenAppPackageFileAsync(fileName);
        using var document = await JsonDocument.ParseAsync(stream);

        if (!document.RootElement.TryGetProperty("Api", out var apiSection))
        {
            return new ApiOptions();
        }

        return new ApiOptions
        {
            DefaultBaseUrl = apiSection.GetProperty("DefaultBaseUrl").GetString() ?? "http://localhost:5000",
            AndroidEmulatorBaseUrl = apiSection.GetProperty("AndroidEmulatorBaseUrl").GetString() ?? "http://10.0.2.2:5000",
            IosSimulatorBaseUrl = apiSection.GetProperty("IosSimulatorBaseUrl").GetString() ?? "http://localhost:5000",
            WindowsBaseUrl = apiSection.GetProperty("WindowsBaseUrl").GetString() ?? "http://localhost:5000"
        };
    }
}
