
using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    private const string BaseUrl =
        "https://www.saucedemo.com/";

    [Test]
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

    [Test]
    public void Login_WithInvalidPassword_ShouldDisplayError()
    {
        Driver.Navigate().GoToUrl(BaseUrl);

        LoginPage loginPage = new LoginPage(Driver);

        loginPage.SubmitCredentials(
            "standard_user",
            "wrong_password"
        );

        string actualError = loginPage.GetErrorMessage();

        Assert.That(
            actualError,
            Does.Contain(
                "Username and password do not match"
            )
        );
    }
}
