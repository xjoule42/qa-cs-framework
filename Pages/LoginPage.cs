
using OpenQA.Selenium;

namespace QaCsFramework.Pages;

public class LoginPage : BasePage
{
    private readonly By _username =
        By.Id("user-name");

    private readonly By _password =
        By.Id("password");

    private readonly By _loginButton =
        By.Id("login-button");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public InventoryPage Login(
        string username,
        string password)
    {
        Wait.WaitForVisible(_username).SendKeys(username);

        Wait.WaitForVisible(_password).SendKeys(password);

        Wait.WaitForClickable(_loginButton).Click();

        return new InventoryPage(Driver);
    }
}
