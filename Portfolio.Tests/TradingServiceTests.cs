using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Tests;

public class TradingServiceTests
{
    private readonly FakePriceProvider provider = new() { Quote = new StockQuote("AAPL", 100) };
    private readonly AppDbContext context;
    private readonly TradingService trading;

    public TradingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new AppDbContext(options);
        trading = new TradingService(context, new PriceService(context, provider));
    }

    [Fact]
    public async Task StartsEmptyWith100000()
    {
        var portfolio = await trading.GetPortfolioAsync();

        Assert.Equal(100000m, portfolio.Cash);
        Assert.Empty(portfolio.Holdings);
    }

    [Fact]
    public async Task BuyingLowersCashAndAddsHolding()
    {
        var result = await trading.TradeAsync(new TradeRequest("AAPL", 2, true));

        Assert.True(result.Succeeded);
        var portfolio = await trading.GetPortfolioAsync();
        Assert.Equal(99800m, portfolio.Cash);
        Assert.Equal(2, Assert.Single(portfolio.Holdings).Quantity);
    }

    [Fact]
    public async Task SellingRaisesCash()
    {
        await trading.TradeAsync(new TradeRequest("AAPL", 2, true));
        await trading.TradeAsync(new TradeRequest("AAPL", 1, false));

        var portfolio = await trading.GetPortfolioAsync();

        Assert.Equal(99900m, portfolio.Cash);
        Assert.Equal(1, Assert.Single(portfolio.Holdings).Quantity);
    }

    [Fact]
    public async Task RefusesToBuyWithoutEnoughCash()
    {
        var result = await trading.TradeAsync(new TradeRequest("AAPL", 2000, true));

        Assert.False(result.Succeeded);
        Assert.Empty((await trading.GetPortfolioAsync()).Holdings);
    }

    [Fact]
    public async Task RefusesToSellMoreThanOwned()
    {
        var result = await trading.TradeAsync(new TradeRequest("AAPL", 1, false));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task RefusesQuantityBelowOne()
    {
        var result = await trading.TradeAsync(new TradeRequest("AAPL", 0, true));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task RefusesUnknownStock()
    {
        provider.Quote = null;

        var result = await trading.TradeAsync(new TradeRequest("XXXXX", 1, true));

        Assert.False(result.Succeeded);
    }


    [Fact]
    public async Task ListsNewestTradeFirst()
    {
        await trading.TradeAsync(new TradeRequest("AAPL", 1, true));
        provider.Quote = new StockQuote("TSLA", 200);
        await trading.TradeAsync(new TradeRequest("TSLA", 1, true));

        var trades = await trading.GetTradesAsync();

        Assert.Equal(2, trades.Count);
        Assert.Equal("TSLA", trades[0].Symbol);
    }

    [Fact]
    public async Task WatchlistHasAllSymbols()
    {
        var watchlist = await trading.GetWatchlistAsync();

        Assert.Equal(TradingService.WatchlistSymbols.Length, watchlist.Count);
        Assert.Contains(watchlist, item => item.Symbol == "AAPL");
    }

    [Fact]
    public async Task ListsBiggestHoldingFirst()
    {
        provider.Quote = new StockQuote("AAPL", 100);
        await trading.TradeAsync(new TradeRequest("AAPL", 5, true));
        provider.Quote = new StockQuote("TSLA", 200);
        await trading.TradeAsync(new TradeRequest("TSLA", 1, true));

        var portfolio = await trading.GetPortfolioAsync();

        Assert.Equal("AAPL", portfolio.Holdings[0].Symbol);
        Assert.Equal("TSLA", portfolio.Holdings[1].Symbol);
    }
}