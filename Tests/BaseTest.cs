using NUnit.Framework;
using OpenQA.Selenium;
using QaCsFramework.Drivers;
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
        Driver = WebDriverFactory.Create(Settings);
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }
}
