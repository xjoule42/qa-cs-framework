
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QaCsFramework.Configuration;

namespace QaCsFramework.Utilities;

public class WaitHelper
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public WaitHelper(IWebDriver driver, int? timeout = null)
    {
        _driver = driver;
        _wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(timeout ?? TestSettings.Current.WaitSeconds)
        );
    }

    public IWebElement WaitForVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(locator);

            return element.Displayed ? element : null;
        });
    }

    public IWebElement WaitForClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(locator);

            return element.Displayed && element.Enabled
                ? element
                : null;
        });
    }
}
