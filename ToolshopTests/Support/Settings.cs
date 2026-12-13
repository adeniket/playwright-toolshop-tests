namespace ToolshopTests.Support;

/// <summary>Environment settings. Override with TOOLSHOP_BASE_URL and TOOLSHOP_API_URL.</summary>
public static class Settings
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("TOOLSHOP_BASE_URL") ?? "https://practicesoftwaretesting.com";

    public static string ApiUrl =>
        Environment.GetEnvironmentVariable("TOOLSHOP_API_URL") ?? "https://api.practicesoftwaretesting.com";
}
