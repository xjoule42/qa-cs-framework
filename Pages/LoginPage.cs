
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

    private readonly By _errorMessage =
        By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void EnterUsername(string username)
    {
        var element = Wait.WaitForVisible(_username);
        element.Clear();
        element.SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        var element = Wait.WaitForVisible(_password);
        element.Clear();
        element.SendKeys(password);
    }

    public void ClickLogin()
    {
        Wait.WaitForClickable(_loginButton).Click();
    }

    public void SubmitCredentials(
        string username,
        string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
    }

    public InventoryPage Login(
        string username,
        string password)
    {
        SubmitCredentials(username, password);

        return new InventoryPage(Driver);
    }

    public string GetErrorMessage()
    {
        return Wait.WaitForVisible(_errorMessage).Text;
    }

    public bool IsLoginFormVisible() =>
        Wait.WaitForVisible(_username).Displayed &&
        Wait.WaitForVisible(_password).Displayed &&
        Wait.WaitForVisible(_loginButton).Displayed;
}
