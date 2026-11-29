using System.Text.Json.Nodes;

namespace Portfolio.Services;

public class FinnhubPriceProvider : IPriceProvider
{
    private readonly HttpClient httpClient;
    private readonly IConfiguration configuration;

    public FinnhubPriceProvider(HttpClient httpClient, IConfiguration configuration)
    {
        httpClient.BaseAddress = new Uri("https://finnhub.io/api/v1/");
        this.httpClient = httpClient;
        this.configuration = configuration;
    }

    public async Task<StockQuote?> GetQuoteAsync(string symbol)
    {
        var apiKey = configuration["Finnhub:ApiKey"];
        var response = await httpClient.GetAsync($"quote?symbol={symbol}&token={apiKey}");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await JsonNode.ParseAsync(await response.Content.ReadAsStreamAsync());
        var price = (decimal?)json?["c"];

        if (price is null or 0)
        {
            return null;
        }

        return new StockQuote(symbol, price.Value);
    }
}