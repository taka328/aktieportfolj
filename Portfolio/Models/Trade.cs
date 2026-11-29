namespace Portfolio.Models;

public class Trade
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public bool IsBuy { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime TradedAt { get; set; }
}