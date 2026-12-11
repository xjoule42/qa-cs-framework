using OpenQA.Selenium;
using QaCsFramework.Utilities;

namespace QaCsFramework.Pages;

public class CartPage : BasePage
{
    private readonly By _list = By.ClassName("cart_list");
    private readonly By _items = By.ClassName("cart_item");
    private readonly By _name = By.ClassName("inventory_item_name");

    public CartPage(IWebDriver driver) : base(driver) { }

    public IReadOnlyList<InventoryProduct> GetProducts()
    {
        Wait.WaitForVisible(_list);
        return Driver.FindElements(_items)
            .Select(item => new InventoryProduct(
                item.FindElement(_name).Text,
                item.FindElement(By.ClassName("inventory_item_desc")).Text,
                PriceHelper.Parse(item.FindElement(By.ClassName("inventory_item_price")).Text)))
            .ToList();
    }

    public void RemoveProduct(string name)
    {
        Wait.WaitForVisible(_list);
        var item = Driver.FindElements(_items)
            .Single(product => product.FindElement(_name).Text == name);
        item.FindElement(By.CssSelector("button[data-test^='remove-']")).Click();
    }

    public int GetCartCount()
    {
        Wait.WaitForVisible(_list);
        var badges = Driver.FindElements(By.ClassName("shopping_cart_badge"));
        return badges.Count == 0 ? 0 : int.Parse(badges.Single().Text);
    }

    public InventoryPage ContinueShopping()
    {
        Wait.WaitForClickable(By.Id("continue-shopping")).Click();
        return new InventoryPage(Driver);
    }

    public CheckoutInformationPage Checkout()
    {
        Wait.WaitForClickable(By.Id("checkout")).Click();
        return new CheckoutInformationPage(Driver);
    }
}
