namespace CardCollector.Api;
using System.Net;
using System.Linq;
using System.Net.Http.Json;

public class ScryfallClient : IScryfallService
{
    private readonly HttpClient _httpClient;
    private readonly IFileLogger _logger;

    public ScryfallClient(HttpClient httpClient, IFileLogger logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    // Search possible card names
    public async Task<List<string>> GetCardSuggestions(string query)
    {
        string url = $"cards/autocomplete?q={Uri.EscapeDataString(query)}";

        var result = await _httpClient.GetFromJsonAsync<CardNameSuggestions>(url);

        return result?.Data ?? new List<string>();
    }

    // Search a card by its exact name
    public async Task<ScryfallCard?> GetCardByName(string name)
    {
        string url = $"cards/named?exact={Uri.EscapeDataString(name)}";

        return await _httpClient.GetFromJsonAsync<ScryfallCard>(url);
    }

    // Search a specific printing by set code and collector number
    public async Task<ScryfallCard?> GetCardBySetAndNumber(string set, string collectorNumber)
    {
        string url = $"cards/{Uri.EscapeDataString(set)}/{Uri.EscapeDataString(collectorNumber)}";

        return await _httpClient.GetFromJsonAsync<ScryfallCard>(url);
    }

    // Search all cards whose name contains the query, following every page of results
    public async Task<List<ScryfallCard>> SearchCards(string query)
    {
        string scryfallQuery = $"name:{query}";

        string? url = $"cards/search?q={Uri.EscapeDataString(scryfallQuery)}&unique=prints";

        var allCards = new List<ScryfallCard>();

        try
        {
            while (url is not null)
            {
                var result = await _httpClient.GetFromJsonAsync<ScryfallSearchResult>(url);

                if (result is null)
                {
                    break;
                }

                allCards.AddRange(result.Data);

                // next_page is a full URL, which HttpClient accepts as-is
                url = result.HasMore ? result.NextPage : null;

                if (url is not null)
                {
                    await Task.Delay(100); // Scryfall asks for 50-100 ms between requests
                }
            }
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            await _logger.LogErrorAsync("Scryfall could not find any results", ex);
            throw;
        }

        return allCards;
    }
}