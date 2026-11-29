namespace Portfolio.Services;

public class DemoPriceProvider : IPriceProvider
{
    public Task<StockQuote?> GetQuoteAsync(string symbol)
    {
        var basePrice = 20 + symbol.Sum(character => character) % 480;
        var change = 1 + (decimal)(Random.Shared.NextDouble() - 0.5) * 0.02m;
        var price = decimal.Round(basePrice * change, 2);

        return Task.FromResult<StockQuote?>(new StockQuote(symbol, price));
    }
}