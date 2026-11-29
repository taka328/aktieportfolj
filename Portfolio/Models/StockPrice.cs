namespace Portfolio.Models;

public class StockPrice
{
    public string Symbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime FetchedAt { get; set; }
}