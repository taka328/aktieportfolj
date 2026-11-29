using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Tests;

public class PortfolioCalculatorTests
{
    private static Trade Buy(string symbol, int quantity, decimal price)
    {
        return new Trade
        {
            Symbol = symbol,
            IsBuy = true,
            Quantity = quantity,
            Price = price,
            TradedAt = DateTime.UtcNow
        };
    }

    private static Trade Sell(string symbol, int quantity, decimal price)
    {
        var trade = Buy(symbol, quantity, price);
        trade.IsBuy = false;

        return trade;
    }

    [Fact]
    public void StartsWith100000InCash()
    {
        var cash = PortfolioCalculator.GetCash(new List<Trade>());

        Assert.Equal(100000m, cash);
    }

    [Fact]
    public void BuyingLowersCash()
    {
        var cash = PortfolioCalculator.GetCash(new List<Trade> { Buy("AAPL", 2, 150) });

        Assert.Equal(99700m, cash);
    }

    [Fact]
    public void SellingRaisesCash()
    {
        var cash = PortfolioCalculator.GetCash(new List<Trade>
        {
            Buy("AAPL", 2, 150),
            Sell("AAPL", 1, 200)
        });

        Assert.Equal(99900m, cash);
    }

    [Fact]
    public void CalculatesAveragePriceForSeveralBuys()
    {
        var holdings = PortfolioCalculator.GetHoldings(new List<Trade>
        {
            Buy("AAPL", 1, 100),
            Buy("AAPL", 3, 200)
        });

        var holding = Assert.Single(holdings);
        Assert.Equal("AAPL", holding.Symbol);
        Assert.Equal(4, holding.Quantity);
        Assert.Equal(175m, holding.AveragePrice);
    }

    [Fact]
    public void KeepsAveragePriceWhenSelling()
    {
        var holdings = PortfolioCalculator.GetHoldings(new List<Trade>
        {
            Buy("AAPL", 2, 100),
            Sell("AAPL", 1, 300)
        });

        var holding = Assert.Single(holdings);
        Assert.Equal(1, holding.Quantity);
        Assert.Equal(100m, holding.AveragePrice);
    }

    [Fact]
    public void KeepsSymbolsApart()
    {
        var holdings = PortfolioCalculator.GetHoldings(new List<Trade>
        {
            Buy("AAPL", 1, 100),
            Buy("TSLA", 2, 200)
        });

        Assert.Equal(2, holdings.Count);
    }

    [Fact]
    public void DoesNotListSoldOutStocks()
    {
        var holdings = PortfolioCalculator.GetHoldings(new List<Trade>
        {
            Buy("AAPL", 2, 100),
            Sell("AAPL", 2, 150)
        });

        Assert.Empty(holdings);
    }
}