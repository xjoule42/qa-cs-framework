
using OpenQA.Selenium;

namespace QaCsFramework.Pages;

public class InventoryPage : BasePage
{
    private readonly By _pageTitle =
        By.ClassName("title");

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public string GetPageTitle()
    {
        return Wait.WaitForVisible(_pageTitle).Text;
    }
}
