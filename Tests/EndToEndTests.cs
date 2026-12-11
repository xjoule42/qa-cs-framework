using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
[Category("E2E")]
[Category("Regression")]
public class EndToEndTests : BaseTest
{
    private const string Backpack = "Sauce Labs Backpack";
    private const string BikeLight = "Sauce Labs Bike Light";
    private InventoryPage _inventory = null!;

    [SetUp]
    public void Login()
    {
        Driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _inventory = new LoginPage(Driver).Login("standard_user", "secret_sauce");
    }

    private CheckoutCompletePage Purchase(CartPage cart, IReadOnlyList<InventoryProduct> expected)
    {
        Assert.That(expected, Is.Not.Empty);
        Assert.That(cart.GetProducts(), Is.EquivalentTo(expected));
        var overview = cart.Checkout().Continue("Test", "Buyer", "87000");
        Assert.That(overview.GetProducts(), Is.EquivalentTo(expected));
        decimal subtotal = expected.Sum(p => p.Price);
        decimal tax = Math.Round(subtotal * 0.08m, 2, MidpointRounding.AwayFromZero);
        Assert.That(overview.GetSubtotal(), Is.EqualTo(subtotal));
        Assert.That(overview.GetTax(), Is.EqualTo(tax));
        Assert.That(overview.GetTotal(), Is.EqualTo(subtotal + tax));
        var complete = overview.Finish();
        Assert.That(complete.GetConfirmationMessage(), Is.EqualTo("Thank you for your order!"));
        Assert.That(Driver.Url, Does.EndWith("/checkout-complete.html"));
        return complete;
    }

    [Test]
    public void Purchase_SingleProduct_ShouldComplete()
    {
        var expected = _inventory.GetProducts().Where(p => p.Name == Backpack).ToList();
        Assert.That(expected.Count, Is.EqualTo(1));
        _inventory.AddProduct(Backpack);
        Purchase(_inventory.OpenCart(), expected);
    }

    [Test]
    public void Purchase_MultipleProducts_ShouldComplete()
    {
        var expected = _inventory.GetProducts()
            .Where(p => p.Name == Backpack || p.Name == BikeLight).ToList();
        Assert.That(expected.Count, Is.EqualTo(2));
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        Purchase(_inventory.OpenCart(), expected);
    }

    [Test]
    public void Purchase_CompletedOrder_ShouldClearCart()
    {
        var expected = _inventory.GetProducts().Where(p => p.Name == Backpack).ToList();
        Assert.That(expected.Count, Is.EqualTo(1));
        _inventory.AddProduct(Backpack);
        var inventory = Purchase(_inventory.OpenCart(), expected).BackHome();
        Assert.That(inventory.GetPageTitle(), Is.EqualTo("Products"));
        Assert.That(inventory.GetCartCount(), Is.Zero);
        Assert.That(inventory.OpenCart().GetProducts(), Is.Empty);
    }

    [Test]
    public void Purchase_CancelAndModifyCart_ShouldCompleteWithRemainingProduct()
    {
        var expected = _inventory.GetProducts()
            .Where(p => p.Name == Backpack || p.Name == BikeLight).ToList();
        Assert.That(expected.Count, Is.EqualTo(2));
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        var cart = _inventory.OpenCart().Checkout().Cancel();
        Assert.That(cart.GetProducts(), Is.EquivalentTo(expected));
        cart.RemoveProduct(Backpack);
        Assert.That(cart.GetCartCount(), Is.EqualTo(1));
        Purchase(cart, expected.Where(p => p.Name == BikeLight).ToList());
    }
}
