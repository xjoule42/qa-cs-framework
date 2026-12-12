using System.Globalization;
using System.Text.Json;

namespace QaCsFramework.Configuration;

public sealed record TestSettings
{
    public string BaseUrl { get; init; } = "https://www.saucedemo.com/";
    public string Browser { get; init; } = "firefox";
    public bool Headless { get; init; }
    public int WaitSeconds { get; init; } = 10;
    public string Username { get; init; } = "standard_user";
    public string Password { get; init; } = "secret_sauce";
    public decimal TaxRate { get; init; } = 0.08m;

    public static TestSettings Current { get; } = Load();

    private static TestSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var settings = JsonSerializer.Deserialize<TestSettings>(File.ReadAllText(path))
            ?? throw new InvalidOperationException("Missing test settings.");
        string Read(string key, string fallback) =>
            Environment.GetEnvironmentVariable("QA_" + key) ?? fallback;

        settings = settings with
        {
            BaseUrl = Read("BASE_URL", settings.BaseUrl).TrimEnd('/') + "/",
            Browser = Read("BROWSER", settings.Browser).Trim().ToLowerInvariant(),
            Headless = bool.Parse(Read("HEADLESS", settings.Headless.ToString())),
            WaitSeconds = int.Parse(Read("WAIT_SECONDS", settings.WaitSeconds.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture),
            Username = Read("USERNAME", settings.Username),
            Password = Read("PASSWORD", settings.Password),
            TaxRate = decimal.Parse(Read("TAX_RATE", settings.TaxRate.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture)
        };
        if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "https" && uri.Scheme != "http") ||
            !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
            throw new InvalidOperationException("QA_BASE_URL must be an absolute HTTP(S) URL without query or fragment.");
        if (settings.Browser is not ("firefox" or "chrome" or "edge"))
            throw new InvalidOperationException("QA_BROWSER must be firefox, chrome or edge.");
        if (settings.WaitSeconds <= 0 || settings.TaxRate < 0 || settings.TaxRate > 1 ||
            string.IsNullOrWhiteSpace(settings.Username) || string.IsNullOrWhiteSpace(settings.Password))
            throw new InvalidOperationException("Invalid wait, tax rate or demo credentials.");
        return settings;
    }
}
