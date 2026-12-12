using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using QaCsFramework.Configuration;

namespace QaCsFramework.Drivers;

public static class WebDriverFactory
{
    public static IWebDriver Create(TestSettings settings)
    {
        IWebDriver driver = settings.Browser switch
        {
            "firefox" => CreateFirefox(settings.Headless),
            "chrome" => CreateChrome(settings.Headless),
            "edge" => CreateEdge(settings.Headless),
            _ => throw new ArgumentException("Unsupported browser. Use firefox, chrome or edge.")
        };

        try
        {
            if (settings.Headless)
                driver.Manage().Window.Size = new System.Drawing.Size(1920, 1080);
            else
                driver.Manage().Window.Maximize();

            return driver;
        }
        catch
        {
            driver.Dispose();
            throw;
        }
    }

    private static IWebDriver CreateFirefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless)
            options.AddArgument("-headless");
        return new FirefoxDriver(options);
    }

    private static IWebDriver CreateChrome(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
            options.AddArgument("--headless");
        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdge(bool headless)
    {
        var options = new EdgeOptions();
        if (headless)
            options.AddArgument("--headless");
        return new EdgeDriver(options);
    }
}
