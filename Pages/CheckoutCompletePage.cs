using OpenQA.Selenium;

namespace QaCsFramework.Pages;

public class CheckoutCompletePage : BasePage
{
    public CheckoutCompletePage(IWebDriver driver) : base(driver) { }

    public string GetPageTitle() => Wait.WaitForVisible(By.ClassName("title")).Text;
    public string GetConfirmationMessage() =>
        Wait.WaitForVisible(By.ClassName("complete-header")).Text;

    public InventoryPage BackHome()
    {
        Wait.WaitForClickable(By.Id("back-to-products")).Click();
        return new InventoryPage(Driver);
    }
}
