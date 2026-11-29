using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public class PriceService
{
    private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(1);

    private readonly AppDbContext db;
    private readonly IPriceProvider provider;

    public PriceService(AppDbContext context, IPriceProvider provider)
    {
        db = context;
        this.provider = provider;
    }

    public async Task<StockPrice?> GetPriceAsync(string symbol)
    {
        symbol = symbol.Trim().ToUpperInvariant();

        var cached = await db.StockPrices.FindAsync(symbol);

        if (cached is not null && DateTime.UtcNow - cached.FetchedAt < CacheTime)
        {
            return cached;
        }

        var quote = await provider.GetQuoteAsync(symbol);

        if (quote is null)
        {
            return cached;
        }

        if (cached is null)
        {
            cached = new StockPrice { Symbol = symbol };
            db.StockPrices.Add(cached);
        }

        cached.Price = quote.Price;
        cached.FetchedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return cached;
    }
}