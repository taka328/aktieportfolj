using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Tests;

public class FakePriceProvider : IPriceProvider
{
    public StockQuote? Quote { get; set; }
    public int Calls { get; private set; }

    public Task<StockQuote?> GetQuoteAsync(string symbol)
    {
        Calls++;

        return Task.FromResult(Quote);
    }
}

public class PriceServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AsksProviderWhenNothingIsCached()
    {
        using var context = CreateContext();
        var provider = new FakePriceProvider { Quote = new StockQuote("AAPL", 200) };
        var service = new PriceService(context, provider);

        var price = await service.GetPriceAsync("AAPL");

        Assert.Equal(200m, price!.Price);
        Assert.Equal(1, provider.Calls);
    }

    [Fact]
    public async Task UsesCacheWhenPriceIsFresh()
    {
        using var context = CreateContext();
        context.StockPrices.Add(new StockPrice
        {
            Symbol = "AAPL",
            Price = 150,
            FetchedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        var provider = new FakePriceProvider { Quote = new StockQuote("AAPL", 200) };
        var service = new PriceService(context, provider);

        var price = await service.GetPriceAsync("AAPL");

        Assert.Equal(150m, price!.Price);
        Assert.Equal(0, provider.Calls);
    }

    [Fact]
    public async Task FetchesAgainWhenCacheIsOld()
    {
        using var context = CreateContext();
        context.StockPrices.Add(new StockPrice
        {
            Symbol = "AAPL",
            Price = 150,
            FetchedAt = DateTime.UtcNow.AddMinutes(-2)
        });
        context.SaveChanges();
        var provider = new FakePriceProvider { Quote = new StockQuote("AAPL", 200) };
        var service = new PriceService(context, provider);

        var price = await service.GetPriceAsync("AAPL");

        Assert.Equal(200m, price!.Price);
        Assert.Equal(1, provider.Calls);
    }

    [Fact]
    public async Task ReturnsOldPriceWhenProviderFails()
    {
        using var context = CreateContext();
        context.StockPrices.Add(new StockPrice
        {
            Symbol = "AAPL",
            Price = 150,
            FetchedAt = DateTime.UtcNow.AddMinutes(-2)
        });
        context.SaveChanges();
        var provider = new FakePriceProvider { Quote = null };
        var service = new PriceService(context, provider);

        var price = await service.GetPriceAsync("AAPL");

        Assert.Equal(150m, price!.Price);
    }

    [Fact]
    public async Task ReturnsNullForUnknownSymbol()
    {
        using var context = CreateContext();
        var provider = new FakePriceProvider { Quote = null };
        var service = new PriceService(context, provider);

        var price = await service.GetPriceAsync("XXXXX");

        Assert.Null(price);
    }
}