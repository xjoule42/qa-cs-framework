using OpenQA.Selenium;

namespace QaCsFramework.Pages;

public class CheckoutInformationPage : BasePage
{
    public CheckoutInformationPage(IWebDriver driver) : base(driver) { }

    public void SubmitInformation(string firstName, string lastName, string postalCode)
    {
        Fill(By.Id("first-name"), firstName);
        Fill(By.Id("last-name"), lastName);
        Fill(By.Id("postal-code"), postalCode);
        Wait.WaitForClickable(By.Id("continue")).Click();
    }

    private void Fill(By locator, string value)
    {
        var field = Wait.WaitForVisible(locator);
        field.Clear();
        if (!string.IsNullOrEmpty(value))
            field.SendKeys(value);
    }

    public CheckoutOverviewPage Continue(string firstName, string lastName, string postalCode)
    {
        SubmitInformation(firstName, lastName, postalCode);
        return new CheckoutOverviewPage(Driver);
    }

    public string GetErrorMessage() =>
        Wait.WaitForVisible(By.CssSelector("[data-test='error']")).Text;

    public CartPage Cancel()
    {
        Wait.WaitForClickable(By.Id("cancel")).Click();
        return new CartPage(Driver);
    }
}
