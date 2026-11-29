using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public class TradingService
{
    public static readonly string[] WatchlistSymbols =
    {
        "AAPL",
        "MSFT",
        "NVDA",
        "AMZN",
        "GOOGL",
        "META",
        "TSLA",
        "JPM",
    };

    private readonly AppDbContext db;
    private readonly PriceService prices;

    public TradingService(AppDbContext context, PriceService prices)
    {
        db = context;
        this.prices = prices;
    }

    public async Task<PortfolioResponse> GetPortfolioAsync()
    {
        var trades = await db.Trades.ToListAsync();
        var cash = PortfolioCalculator.GetCash(trades);
        var holdings = new List<HoldingResponse>();

        foreach (var holding in PortfolioCalculator.GetHoldings(trades))
        {
            var stockPrice = await prices.GetPriceAsync(holding.Symbol);
            var currentPrice = stockPrice?.Price ?? holding.AveragePrice;
            var value = currentPrice * holding.Quantity;

            holdings.Add(new HoldingResponse(
                holding.Symbol,
                holding.Quantity,
                holding.AveragePrice,
                currentPrice,
                value,
                value - holding.AveragePrice * holding.Quantity));
        }

        holdings.Sort((first, second) => second.Value.CompareTo(first.Value));

        var totalValue = cash + holdings.Sum(item => item.Value);

        return new PortfolioResponse(
            cash,
            totalValue,
            totalValue - PortfolioCalculator.StartingCash,
            holdings);
    }

    public async Task<List<Trade>> GetTradesAsync()
    {
        return await db.Trades
    .OrderByDescending(trade => trade.TradedAt)
    .ThenByDescending(trade => trade.Id)
    .ToListAsync();
    }

    public async Task<List<WatchlistItem>> GetWatchlistAsync()
    {
        var items = new List<WatchlistItem>();

        foreach (var symbol in WatchlistSymbols)
        {
            var stockPrice = await prices.GetPriceAsync(symbol);

            if (stockPrice is not null)
            {
                items.Add(new WatchlistItem(symbol, stockPrice.Price));
            }
        }

        return items;
    }

    public async Task<TradeResult> TradeAsync(TradeRequest request)
    {
        if (request.Quantity <= 0)
        {
            return TradeResult.Fail("Antalet måste vara större än noll.");
        }

        var stockPrice = await prices.GetPriceAsync(request.Symbol);

        if (stockPrice is null)
        {
            return TradeResult.Fail("Aktien hittades inte.");
        }

        var trades = await db.Trades.ToListAsync();

        if (request.IsBuy)
        {
            var cost = stockPrice.Price * request.Quantity;

            if (cost > PortfolioCalculator.GetCash(trades))
            {
                return TradeResult.Fail("Du har inte råd.");
            }
        }
        else
        {
            var holding = PortfolioCalculator.GetHoldings(trades)
                .FirstOrDefault(item => item.Symbol == stockPrice.Symbol);

            if (holding is null || holding.Quantity < request.Quantity)
            {
                return TradeResult.Fail("Du äger inte så många.");
            }
        }

        db.Trades.Add(new Trade
        {
            Symbol = stockPrice.Symbol,
            IsBuy = request.IsBuy,
            Quantity = request.Quantity,
            Price = stockPrice.Price,
            TradedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        return TradeResult.Ok();
    }
}