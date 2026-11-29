using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var finnhubKey = builder.Configuration["Finnhub:ApiKey"];

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.IsNullOrEmpty(connectionString))
    {
        options.UseInMemoryDatabase("Portfolio");
    }
    else
    {
        options.UseNpgsql(connectionString);
    }
});

if (string.IsNullOrEmpty(finnhubKey))
{
    builder.Services.AddScoped<IPriceProvider, DemoPriceProvider>();
}
else
{
    builder.Services.AddHttpClient<IPriceProvider, FinnhubPriceProvider>();
}

builder.Services.AddScoped<PriceService>();
builder.Services.AddScoped<TradingService>();

var app = builder.Build();

if (string.IsNullOrEmpty(connectionString))
{
    app.Logger.LogWarning("Ingen connection string hittades, använder databasen i minnet.");
}

if (string.IsNullOrEmpty(finnhubKey))
{
    app.Logger.LogWarning("Ingen Finnhub-nyckel hittades, använder demopriser.");
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!string.IsNullOrEmpty(connectionString))
    {
        db.Database.Migrate();
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/prices/{symbol}", async (string symbol, PriceService prices) =>
{
    var stockPrice = await prices.GetPriceAsync(symbol);

    return stockPrice is null ? Results.NotFound() : Results.Ok(stockPrice);
});

app.MapGet("/api/portfolio", async (TradingService trading) =>
{
    var portfolio = await trading.GetPortfolioAsync();

    return Results.Ok(portfolio);
});

app.MapPost("/api/trades", async (TradeRequest request, TradingService trading) =>
{
    var result = await trading.TradeAsync(request);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new { result.Error });
    }

    return Results.Ok(await trading.GetPortfolioAsync());
});

app.MapGet("/api/trades", async (TradingService trading) =>
{
    var trades = await trading.GetTradesAsync();

    return Results.Ok(trades);
});

app.MapGet("/api/watchlist", async (TradingService trading) =>
{
    var watchlist = await trading.GetWatchlistAsync();

    return Results.Ok(watchlist);
});

app.Run();