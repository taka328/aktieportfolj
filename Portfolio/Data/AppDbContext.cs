using Microsoft.EntityFrameworkCore;
using Portfolio.Models;

namespace Portfolio.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<StockPrice> StockPrices => Set<StockPrice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StockPrice>().HasKey(stockPrice => stockPrice.Symbol);
        modelBuilder.Entity<StockPrice>()
            .Property(stockPrice => stockPrice.Price)
            .HasPrecision(18, 4);
        modelBuilder.Entity<Trade>()
            .Property(trade => trade.Price)
            .HasPrecision(18, 4);
    }
}