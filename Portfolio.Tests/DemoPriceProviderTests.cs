using Portfolio.Services;

namespace Portfolio.Tests;

public class DemoPriceProviderTests
{
    [Fact]
    public async Task GivesAPriceForAnySymbol()
    {
        var provider = new DemoPriceProvider();

        var quote = await provider.GetQuoteAsync("AAPL");

        Assert.NotNull(quote);
        Assert.InRange(quote.Price, 20m, 500m);
    }

    [Fact]
    public async Task GivesAlmostSamePriceEveryTime()
    {
        var provider = new DemoPriceProvider();

        var first = await provider.GetQuoteAsync("AAPL");
        var second = await provider.GetQuoteAsync("AAPL");

        Assert.InRange(second!.Price, first!.Price * 0.98m, first.Price * 1.02m);
    }
}