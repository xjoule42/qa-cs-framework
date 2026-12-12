using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    public void Login_WithValidCredentials_ShouldDisplayProducts()
    {
        Driver.Navigate().GoToUrl(BaseUrl);

        LoginPage loginPage = new LoginPage(Driver);

        InventoryPage inventoryPage = loginPage.Login(
            Settings.Username,
            Settings.Password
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
        loginPage.SubmitCredentials(
            username == "standard_user" ? Settings.Username : username,
            password == "secret_sauce" ? Settings.Password : password);

        Assert.That(loginPage.GetErrorMessage(), Does.Contain(expectedError));
        Assert.That(Driver.Url, Is.EqualTo(BaseUrl));
    }

    [Test]
    [Category("Regression")]
    public void Logout_ShouldReturnToLoginAndBlockInventory()
    {
        Driver.Navigate().GoToUrl(BaseUrl);
        var login = new LoginPage(Driver)
            .Login(Settings.Username, Settings.Password).Logout();

        Assert.That(login.IsLoginFormVisible(), Is.True);
        Assert.That(Driver.Url, Is.EqualTo(BaseUrl));

        Driver.Navigate().GoToUrl(BaseUrl + "inventory.html");
        Assert.That(login.GetErrorMessage(), Does.Contain("You can only access"));
        Assert.That(Driver.Url, Is.EqualTo(BaseUrl));
    }

    [Test]
    [Category("Regression")]
    public void Inventory_WithoutAuthentication_ShouldRedirectToLogin()
    {
        Driver.Navigate().GoToUrl(BaseUrl + "inventory.html");
        var login = new LoginPage(Driver);
        Assert.That(login.GetErrorMessage(), Does.Contain("You can only access"));
        Assert.That(login.IsLoginFormVisible(), Is.True);
        Assert.That(Driver.Url, Is.EqualTo(BaseUrl));
    }
}
