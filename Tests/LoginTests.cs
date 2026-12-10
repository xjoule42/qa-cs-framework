using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    private const string BaseUrl =
        "https://www.saucedemo.com/";

    [Test]
    [Category("Smoke")]
    public void Login_WithValidCredentials_ShouldDisplayProducts()
    {
        Driver.Navigate().GoToUrl(BaseUrl);

        LoginPage loginPage = new LoginPage(Driver);

        InventoryPage inventoryPage = loginPage.Login(
            "standard_user",
            "secret_sauce"
        );

        string actualTitle = inventoryPage.GetPageTitle();

        Assert.That(actualTitle, Is.EqualTo("Products"));
    }

    [TestCase("standard_user", "wrong_password",
        "Username and password do not match", TestName = "Login_WithInvalidPassword_ShouldDisplayError")]
    [TestCase("invalid_user", "secret_sauce",
        "Username and password do not match", TestName = "Login_WithInvalidUsername_ShouldDisplayError")]
    [TestCase("locked_out_user", "secret_sauce",
        "Sorry, this user has been locked out.", TestName = "Login_WithLockedUser_ShouldDisplayError")]
    [TestCase("", "secret_sauce",
        "Username is required", TestName = "Login_WithEmptyUsername_ShouldDisplayError")]
    [TestCase("standard_user", "",
        "Password is required", TestName = "Login_WithEmptyPassword_ShouldDisplayError")]
    [TestCase("", "",
        "Username is required", TestName = "Login_WithEmptyCredentials_ShouldDisplayError")]
    [Category("Regression")]
    public void Login_WithInvalidCredentials_ShouldDisplayError(
        string username,
        string password,
        string expectedError)
    {
        Driver.Navigate().GoToUrl(BaseUrl);

        LoginPage loginPage = new LoginPage(Driver);
        loginPage.SubmitCredentials(username, password);

        Assert.That(loginPage.GetErrorMessage(), Does.Contain(expectedError));
        Assert.That(Driver.Url, Is.EqualTo(BaseUrl));
    }
}
