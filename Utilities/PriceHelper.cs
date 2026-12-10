using System.Globalization;

namespace QaCsFramework.Utilities;

public static class PriceHelper
{
    public static decimal Parse(string price)
    {
        return decimal.Parse(price.Trim(), NumberStyles.Currency,
            CultureInfo.GetCultureInfo("en-US"));
    }
}
