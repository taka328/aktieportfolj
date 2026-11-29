using Portfolio.Models;

namespace Portfolio.Services;

public static class PortfolioCalculator
{
    public const decimal StartingCash = 100000m;

    public static decimal GetCash(IEnumerable<Trade> trades)
    {
        var cash = StartingCash;

        foreach (var trade in trades)
        {
            var amount = trade.Price * trade.Quantity;

            if (trade.IsBuy)
            {
                cash -= amount;
            }
            else
            {
                cash += amount;
            }
        }

        return cash;
    }

    public static List<Holding> GetHoldings(IEnumerable<Trade> trades)
    {
        var holdings = new Dictionary<string, Holding>();

        foreach (var trade in trades)
        {
            if (!holdings.TryGetValue(trade.Symbol, out var holding))
            {
                holding = new Holding { Symbol = trade.Symbol };
                holdings[trade.Symbol] = holding;
            }

            var previousCost = holding.AveragePrice * holding.Quantity;

            if (trade.IsBuy)
            {
                holding.Quantity += trade.Quantity;
                holding.AveragePrice = holding.Quantity > 0
                    ? (previousCost + trade.Price * trade.Quantity) / holding.Quantity
                    : 0;
            }
            else
            {
                holding.Quantity -= trade.Quantity;
                holding.AveragePrice = holding.Quantity > 0 ? holding.AveragePrice : 0;
            }
        }

        return holdings.Values.Where(holding => holding.Quantity > 0).ToList();
    }
}