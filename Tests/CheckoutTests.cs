using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
[Category("Regression")]
public class CheckoutTests : BaseTest
{
    private const decimal TaxRate = 0.08m;
    private CartPage _cart = null!;

    [SetUp]
    public void PrepareCart()
    {
        Driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        var inventory = new LoginPage(Driver).Login("standard_user", "secret_sauce");
        inventory.AddProduct("Sauce Labs Backpack");
        inventory.AddProduct("Sauce Labs Bike Light");
        _cart = inventory.OpenCart();
    }

    private CheckoutOverviewPage OpenOverview() =>
        _cart.Checkout().Continue("Test", "Buyer", "87000");

    [Test]
    public void Checkout_ValidInformation_ShouldOpenOverview()
    {
        var overview = OpenOverview();
        Assert.That(overview.GetPageTitle(), Is.EqualTo("Checkout: Overview"));
        Assert.That(Driver.Url, Does.EndWith("/checkout-step-two.html"));
    }

    [TestCase("", "Buyer", "87000", "First Name is required", TestName = "Checkout_EmptyFirstName_ShouldDisplayError")]
    [TestCase("Test", "", "87000", "Last Name is required", TestName = "Checkout_EmptyLastName_ShouldDisplayError")]
    [TestCase("Test", "Buyer", "", "Postal Code is required", TestName = "Checkout_EmptyPostalCode_ShouldDisplayError")]
    public void Checkout_MissingInformation_ShouldDisplayError(
        string firstName, string lastName, string postalCode, string expectedError)
    {
        var information = _cart.Checkout();
        information.SubmitInformation(firstName, lastName, postalCode);
        Assert.That(information.GetErrorMessage(), Does.Contain(expectedError));
        Assert.That(Driver.Url, Does.EndWith("/checkout-step-one.html"));
    }

    [Test]
    public void Checkout_OverviewProducts_ShouldMatchCart()
    {
        var expected = _cart.GetProducts();
        Assert.That(expected.Count, Is.EqualTo(2));
        Assert.That(OpenOverview().GetProducts(), Is.EquivalentTo(expected));
    }

    [Test]
    public void Checkout_Subtotal_ShouldEqualProductPrices()
    {
        var products = _cart.GetProducts();
        Assert.That(products.Count, Is.EqualTo(2));
        Assert.That(OpenOverview().GetSubtotal(), Is.EqualTo(products.Sum(p => p.Price)));
    }

    [Test]
    public void Checkout_Tax_ShouldMatchExpectedRate()
    {
        var products = _cart.GetProducts();
        Assert.That(products.Count, Is.EqualTo(2));
        decimal expectedTax = Math.Round(products.Sum(p => p.Price) * TaxRate,
            2, MidpointRounding.AwayFromZero);
        Assert.That(OpenOverview().GetTax(), Is.EqualTo(expectedTax));
    }

    [Test]
    public void Checkout_Total_ShouldEqualSubtotalPlusTax()
    {
        var products = _cart.GetProducts();
        Assert.That(products.Count, Is.EqualTo(2));
        decimal subtotal = products.Sum(p => p.Price);
        decimal tax = Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        var overview = OpenOverview();
        Assert.That(overview.GetTotal(), Is.EqualTo(subtotal + tax));
        Assert.That(overview.GetTotal(), Is.EqualTo(overview.GetSubtotal() + overview.GetTax()));
    }

    [Test]
    public void Checkout_Cancel_ShouldReturnToCartWithProducts()
    {
        var expected = _cart.GetProducts();
        Assert.That(expected.Count, Is.EqualTo(2));
        var cart = _cart.Checkout().Cancel();
        Assert.That(Driver.Url, Does.EndWith("/cart.html"));
        Assert.That(cart.GetProducts(), Is.EquivalentTo(expected));
    }

    [Test]
    [Category("Smoke")]
    public void Checkout_Finish_ShouldConfirmOrder()
    {
        var complete = OpenOverview().Finish();
        Assert.That(complete.GetPageTitle(), Is.EqualTo("Checkout: Complete!"));
        Assert.That(complete.GetConfirmationMessage(), Is.EqualTo("Thank you for your order!"));
        Assert.That(Driver.Url, Does.EndWith("/checkout-complete.html"));
    }
}
