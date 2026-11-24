
using OpenQA.Selenium;
using QaCsFramework.Utilities;

namespace QaCsFramework.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WaitHelper Wait { get; }

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WaitHelper(driver);
    }
}
