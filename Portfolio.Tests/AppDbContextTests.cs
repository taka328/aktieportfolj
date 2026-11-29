using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Tests;

public class AppDbContextTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void SavsAndReadTrade()
    {
        using var context = CreateContext();

        context.Trades.Add(new Trade
        {
            Symbol = "AAPL",
            IsBuy = true,
            Quantity = 2,
            Price = 150,
            TradedAt = DateTime.UtcNow
        });
        context.SaveChanges();

        var trade = context.Trades.Single();

        Assert.Equal("AAPL", trade.Symbol);
        Assert.Equal(2, trade.Quantity);
        Assert.True(trade.IsBuy);
    }

    [Fact]
    public void SaveAndReadStockPrice()
    {
        using var context = CreateContext();

        context.StockPrices.Add(new StockPrice
        {
            Symbol = "AAPL",
            Price = 228.87m,
            FetchedAt = DateTime.UtcNow
        });
        context.SaveChanges();

        var stockPrice = context.StockPrices.Single();

        Assert.Equal("AAPL", stockPrice.Symbol);
        Assert.Equal(228.87m, stockPrice.Price);
    }

    [Fact]
    public void ReplacesOldPriceForSameSymbol()
    {
        using var context = CreateContext();

        context.StockPrices.Add(new StockPrice { Symbol = "AAPL", Price = 200 });
        context.SaveChanges();

        context.StockPrices.Remove(context.StockPrices.Single());
        context.StockPrices.Add(new StockPrice { Symbol = "AAPL", Price = 210 });
        context.SaveChanges();

        var stockPrice = context.StockPrices.Single();

        Assert.Equal(210m, stockPrice.Price);
    }
}