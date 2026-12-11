using OpenQA.Selenium;
using QaCsFramework.Utilities;

namespace QaCsFramework.Pages;

public class CheckoutOverviewPage : BasePage
{
    public CheckoutOverviewPage(IWebDriver driver) : base(driver) { }

    public string GetPageTitle() => Wait.WaitForVisible(By.ClassName("title")).Text;

    public IReadOnlyList<InventoryProduct> GetProducts()
    {
        Wait.WaitForVisible(By.ClassName("cart_list"));
        return Driver.FindElements(By.ClassName("cart_item"))
            .Select(item => new InventoryProduct(
                item.FindElement(By.ClassName("inventory_item_name")).Text,
                item.FindElement(By.ClassName("inventory_item_desc")).Text,
                PriceHelper.Parse(item.FindElement(By.ClassName("inventory_item_price")).Text)))
            .ToList();
    }

    private decimal ReadAmount(string className, string prefix)
    {
        string text = Wait.WaitForVisible(By.ClassName(className)).Text;
        if (!text.StartsWith(prefix, StringComparison.Ordinal))
            throw new FormatException($"Unexpected checkout amount: {text}");
        return PriceHelper.Parse(text[prefix.Length..]);
    }

    public decimal GetSubtotal() => ReadAmount("summary_subtotal_label", "Item total:");
    public decimal GetTax() => ReadAmount("summary_tax_label", "Tax:");
    public decimal GetTotal() => ReadAmount("summary_total_label", "Total:");

    public CheckoutCompletePage Finish()
    {
        Wait.WaitForClickable(By.Id("finish")).Click();
        return new CheckoutCompletePage(Driver);
    }
}
