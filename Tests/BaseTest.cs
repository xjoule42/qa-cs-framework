using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using QaCsFramework.Configuration;

namespace QaCsFramework.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected static TestSettings Settings => TestSettings.Current;
    protected static string BaseUrl => Settings.BaseUrl;

    [SetUp]
    public void SetUp()
    {
        var options = new FirefoxOptions();
        if (Settings.Headless)
            options.AddArgument("-headless");

        Driver = new FirefoxDriver(options);

        if (Settings.Headless)
            Driver.Manage().Window.Size = new System.Drawing.Size(1920, 1080);
        else
            Driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }
}
