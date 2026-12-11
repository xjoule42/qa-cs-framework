using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QaCsFramework.Utilities;

namespace QaCsFramework.Pages;

public record InventoryProduct(string Name, string Description, decimal Price);

public enum InventorySort
{
    NameAscending,
    NameDescending,
    PriceAscending,
    PriceDescending
}

public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.ClassName("title");
    private readonly By _items = By.ClassName("inventory_item");
    private readonly By _name = By.ClassName("inventory_item_name");
    private readonly By _description = By.ClassName("inventory_item_desc");
    private readonly By _price = By.ClassName("inventory_item_price");
    private readonly By _sort = By.ClassName("product_sort_container");

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public string GetPageTitle()
    {
        return Wait.WaitForVisible(_pageTitle).Text;
    }

    public IReadOnlyList<InventoryProduct> GetProducts()
    {
        Wait.WaitForVisible(_items);

        return Driver.FindElements(_items)
            .Select(item => new InventoryProduct(
                item.FindElement(_name).Text,
                item.FindElement(_description).Text,
                PriceHelper.Parse(item.FindElement(_price).Text)))
            .ToList();
    }

    public void SortBy(InventorySort sort)
    {
        string value = sort switch
        {
            InventorySort.NameAscending => "az",
            InventorySort.NameDescending => "za",
            InventorySort.PriceAscending => "lohi",
            InventorySort.PriceDescending => "hilo",
            _ => throw new ArgumentOutOfRangeException(nameof(sort))
        };

        new SelectElement(Wait.WaitForClickable(_sort)).SelectByValue(value);
    }

    public ProductDetailsPage OpenProduct(string name)
    {
        Wait.WaitForVisible(_items);
        var item = Driver.FindElements(_items)
            .Single(product => product.FindElement(_name).Text == name);

        item.FindElement(_name).Click();
        return new ProductDetailsPage(Driver);
    }

    public void AddProduct(string name)
    {
        Wait.WaitForVisible(_items);
        var item = Driver.FindElements(_items)
            .Single(product => product.FindElement(_name).Text == name);
        item.FindElement(By.CssSelector("button[data-test^='add-to-cart-']")).Click();
    }

    public int GetCartCount()
    {
        Wait.WaitForVisible(By.ClassName("shopping_cart_link"));
        var badges = Driver.FindElements(By.ClassName("shopping_cart_badge"));
        return badges.Count == 0 ? 0 : int.Parse(badges.Single().Text);
    }

    public CartPage OpenCart()
    {
        Wait.WaitForClickable(By.ClassName("shopping_cart_link")).Click();
        return new CartPage(Driver);
    }

    public LoginPage Logout()
    {
        Wait.WaitForClickable(By.Id("react-burger-menu-btn")).Click();
        Wait.WaitForClickable(By.Id("logout_sidebar_link")).Click();
        return new LoginPage(Driver);
    }
}
