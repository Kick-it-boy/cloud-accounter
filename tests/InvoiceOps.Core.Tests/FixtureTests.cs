using System.Globalization;
using System.Text.Json;
using InvoiceOps.Core;
using Xunit;

public class FixtureTests
{
    [Theory]
    [InlineData("valid", true, "0.00")]
    [InlineData("exceeded", false, "240.00")]
    public void CheckExample(string name, bool passed, string difference)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "fixtures", "invoices", name + ".json");
        using var document = JsonDocument.Parse(File.ReadAllText(file));
        var data = document.RootElement;
        decimal Number(string key) => decimal.Parse(data.GetProperty(key).GetString()!, CultureInfo.InvariantCulture);
        Assert.Equal(InvoiceStatus.REVIEW_REQUIRED.ToString(), data.GetProperty("status").GetString());
        Assert.Equal(12m, Number("authorizedHours"));
        Assert.Equal(8m, Number("receivedHours"));
        Assert.Equal(120m, Number("unitPrice"));
        Assert.Equal(Number("billedHours") * Number("unitPrice"), Number("subtotal"));
        var match = data.GetProperty("matchingResult");
        Assert.Equal(passed, match.GetProperty("passed").GetBoolean());
        Assert.Equal(difference, match.GetProperty("differenceAmount").GetString());
        Assert.Equal(decimal.Parse(difference, CultureInfo.InvariantCulture),
            Number("subtotal") - Number("receivedHours") * Number("unitPrice"));
        var issues = match.GetProperty("issues");
        Assert.Equal(passed ? 0 : 1, issues.GetArrayLength());
        if (!passed) Assert.Equal("RECEIPT_QTY_EXCEEDED", issues[0].GetProperty("code").GetString());
    }
}
