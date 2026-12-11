using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
[Category("Regression")]
public class CartTests : BaseTest
{
    private const string Backpack = "Sauce Labs Backpack";
    private const string BikeLight = "Sauce Labs Bike Light";
    private InventoryPage _inventory = null!;

    [SetUp]
    public void OpenInventory()
    {
        Driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _inventory = new LoginPage(Driver).Login("standard_user", "secret_sauce");
    }

    [Test]
    [Category("Smoke")]
    public void Cart_AddSingleProduct_ShouldContainProduct()
    {
        _inventory.AddProduct(Backpack);
        Assert.That(_inventory.OpenCart().GetProducts().Select(p => p.Name),
            Is.EqualTo(new[] { Backpack }));
    }

    [Test]
    public void Cart_AddMultipleProducts_ShouldContainAllProducts()
    {
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        Assert.That(_inventory.OpenCart().GetProducts().Select(p => p.Name),
            Is.EquivalentTo(new[] { Backpack, BikeLight }));
    }

    [Test]
    public void Cart_RemoveProduct_ShouldKeepRemainingProduct()
    {
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        var cart = _inventory.OpenCart();
        cart.RemoveProduct(Backpack);
        Assert.That(cart.GetProducts().Select(p => p.Name),
            Is.EqualTo(new[] { BikeLight }));
    }

    [Test]
    public void Cart_RemoveAllProducts_ShouldBeEmpty()
    {
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        var cart = _inventory.OpenCart();
        cart.RemoveProduct(Backpack);
        cart.RemoveProduct(BikeLight);
        Assert.That(cart.GetProducts(), Is.Empty);
        Assert.That(cart.GetCartCount(), Is.Zero);
    }

    [Test]
    public void Cart_Badge_ShouldReflectAddAndRemove()
    {
        Assert.That(_inventory.GetCartCount(), Is.Zero);
        _inventory.AddProduct(Backpack);
        Assert.That(_inventory.GetCartCount(), Is.EqualTo(1));
        _inventory.AddProduct(BikeLight);
        Assert.That(_inventory.GetCartCount(), Is.EqualTo(2));
        var cart = _inventory.OpenCart();
        Assert.That(cart.GetCartCount(), Is.EqualTo(2));
        cart.RemoveProduct(Backpack);
        Assert.That(cart.GetCartCount(), Is.EqualTo(1));
        cart.RemoveProduct(BikeLight);
        Assert.That(cart.GetCartCount(), Is.Zero);
    }

    [Test]
    public void Cart_ProductInformation_ShouldMatchInventory()
    {
        var expected = _inventory.GetProducts()
            .Where(p => p.Name == Backpack || p.Name == BikeLight).ToList();
        Assert.That(expected.Count, Is.EqualTo(2));
        _inventory.AddProduct(Backpack);
        _inventory.AddProduct(BikeLight);
        Assert.That(_inventory.OpenCart().GetProducts(), Is.EquivalentTo(expected));
    }

    [Test]
    public void Cart_ContinueShopping_ShouldReturnToInventory()
    {
        _inventory.AddProduct(Backpack);
        var inventory = _inventory.OpenCart().ContinueShopping();
        Assert.That(inventory.GetPageTitle(), Is.EqualTo("Products"));
        Assert.That(Driver.Url, Does.EndWith("/inventory.html"));
    }

    [Test]
    public void Cart_Navigation_ShouldPreserveProducts()
    {
        _inventory.AddProduct(Backpack);
        var inventory = _inventory.OpenCart().ContinueShopping();
        var details = inventory.OpenProduct(BikeLight);
        details.AddProduct();
        inventory = details.BackToProducts();
        Assert.That(inventory.GetCartCount(), Is.EqualTo(2));
        Assert.That(inventory.OpenCart().GetProducts().Select(p => p.Name),
            Is.EquivalentTo(new[] { Backpack, BikeLight }));
    }
}
