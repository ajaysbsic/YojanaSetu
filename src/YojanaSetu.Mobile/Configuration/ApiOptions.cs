namespace YojanaSetu.Mobile.Configuration;

public sealed class ApiOptions
{
    public string DefaultBaseUrl { get; set; } = "http://localhost:5000";
    public string AndroidEmulatorBaseUrl { get; set; } = "http://10.0.2.2:5000";
    public string IosSimulatorBaseUrl { get; set; } = "http://localhost:5000";
    public string WindowsBaseUrl { get; set; } = "http://localhost:5000";
}
