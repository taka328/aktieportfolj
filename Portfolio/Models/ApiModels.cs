namespace Portfolio.Models;

public record TradeRequest(string Symbol, int Quantity, bool IsBuy);

public record HoldingResponse(
    string Symbol,
    int Quantity,
    decimal AveragePrice,
    decimal CurrentPrice,
    decimal Value,
    decimal Profit);

public record PortfolioResponse(
    decimal Cash,
    decimal TotalValue,
    decimal TotalProfit,
    List<HoldingResponse> Holdings);

public record TradeResult(bool Succeeded, string? Error)
{
    public static TradeResult Ok()
    {
        return new TradeResult(true, null);
    }

    public static TradeResult Fail(string error)
    {
        return new TradeResult(false, error);
    }

}

public record WatchlistItem(string Symbol, decimal Price);