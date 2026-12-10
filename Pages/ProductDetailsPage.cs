using OpenQA.Selenium;
using QaCsFramework.Utilities;

namespace QaCsFramework.Pages;

public class ProductDetailsPage : BasePage
{
    private readonly By _name = By.ClassName("inventory_details_name");
    private readonly By _description = By.ClassName("inventory_details_desc");
    private readonly By _price = By.ClassName("inventory_details_price");

    public ProductDetailsPage(IWebDriver driver) : base(driver)
    {
    }

    public InventoryProduct GetProduct()
    {
        return new InventoryProduct(
            Wait.WaitForVisible(_name).Text,
            Wait.WaitForVisible(_description).Text,
            PriceHelper.Parse(Wait.WaitForVisible(_price).Text));
    }
}
