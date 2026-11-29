namespace Portfolio.Services;

public interface IPriceProvider
{
    Task<StockQuote?> GetQuoteAsync(string symbol);
}