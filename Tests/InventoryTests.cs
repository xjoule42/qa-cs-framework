using NUnit.Framework;
using QaCsFramework.Pages;

namespace QaCsFramework.Tests;

[TestFixture]
[Category("Regression")]
public class InventoryTests : BaseTest
{
    private InventoryPage _inventory = null!;

    [SetUp]
    public void OpenInventory()
    {
        Driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _inventory = new LoginPage(Driver).Login("standard_user", "secret_sauce");
    }

    [Test]
    public void Inventory_ShouldDisplayExpectedCatalog()
    {
        var products = _inventory.GetProducts();
        string[] expectedNames =
        {
            "Sauce Labs Backpack",
            "Sauce Labs Bike Light",
            "Sauce Labs Bolt T-Shirt",
            "Sauce Labs Fleece Jacket",
            "Sauce Labs Onesie",
            "Test.allTheThings() T-Shirt (Red)"
        };

        Assert.That(_inventory.GetPageTitle(), Is.EqualTo("Products"));
        Assert.That(products.Select(p => p.Name), Is.EquivalentTo(expectedNames));
        Assert.That(products.All(p => p.Price > 0 &&
            !string.IsNullOrWhiteSpace(p.Description)), Is.True);
    }

    [Test]
    public void Inventory_ProductDetails_ShouldMatchCatalog()
    {
        var expected = _inventory.GetProducts()
            .Single(p => p.Name == "Sauce Labs Backpack");

        var actual = _inventory.OpenProduct(expected.Name).GetProduct();

        Assert.That(actual, Is.EqualTo(expected));
    }

    [TestCase(InventorySort.NameAscending)]
    [TestCase(InventorySort.NameDescending)]
    [TestCase(InventorySort.PriceAscending)]
    [TestCase(InventorySort.PriceDescending)]
    public void Inventory_Sort_ShouldPreserveProductsAndOrder(InventorySort sort)
    {
        var before = _inventory.GetProducts();
        Assert.That(before.Count, Is.GreaterThan(1));

        _inventory.SortBy(sort);
        var after = _inventory.GetProducts();

        Assert.That(after, Is.EquivalentTo(before));

        switch (sort)
        {
            case InventorySort.NameAscending:
                Assert.That(after.Select(p => p.Name),
                    Is.EqualTo(before.Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal)));
                break;
            case InventorySort.NameDescending:
                Assert.That(after.Select(p => p.Name),
                    Is.EqualTo(before.Select(p => p.Name).OrderByDescending(n => n, StringComparer.Ordinal)));
                break;
            case InventorySort.PriceAscending:
                Assert.That(after.Select(p => p.Price),
                    Is.EqualTo(before.Select(p => p.Price).OrderBy(p => p)));
                break;
            case InventorySort.PriceDescending:
                Assert.That(after.Select(p => p.Price),
                    Is.EqualTo(before.Select(p => p.Price).OrderByDescending(p => p)));
                break;
        }
    }
}
