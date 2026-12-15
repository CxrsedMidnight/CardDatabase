using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CardCollectorApp;

public class CardApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:5196";

    public CardApiService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
    }

    private static async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(HttpMethod method, string relativeOrAbsoluteUrl, object? jsonBody = null)
    {
        string? token = await SecureStorage.Default.GetAsync(LoginPage.TokenStorageKey);

        var request = new HttpRequestMessage(method, relativeOrAbsoluteUrl);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (jsonBody is not null)
        {
            request.Content = JsonContent.Create(jsonBody);
        }

        return request;
    }

    public async Task<List<Card>> GetAllCardsAsync()
    {
        var cards = await _httpClient.GetFromJsonAsync<List<Card>>($"{BaseUrl}/api/cards");
        return cards ?? [];
    }

    public async Task<List<Card>> SearchCardsAsync(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return [];
        }

        var encodedName = Uri.EscapeDataString(name.Trim());
        var cards = await _httpClient.GetFromJsonAsync<List<Card>>($"{BaseUrl}/api/cards/search?name={encodedName}");
        return cards ?? [];
    }

    public async Task<List<CollectionItem>> GetCollectionAsync()
    {
        using HttpRequestMessage request = await CreateAuthorizedRequestAsync(HttpMethod.Get, $"{BaseUrl}/api/collection");
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<List<CollectionItem>>();
        return items ?? [];
    }

    public async Task<CollectionItem> AddToCollectionAsync(Guid cardId)
    {
        var newItem = new CollectionItem
        {
            CardID = cardId,
            Quantity = 1
        };

        using HttpRequestMessage request = await CreateAuthorizedRequestAsync(HttpMethod.Post, $"{BaseUrl}/api/collection", newItem);
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var saved = await response.Content.ReadFromJsonAsync<CollectionItem>();
        return saved ?? newItem;
    }

    public async Task<int> IncrementQuantityAsync(int collectionItemId)
    {
        using HttpRequestMessage request = await CreateAuthorizedRequestAsync(HttpMethod.Post, $"{BaseUrl}/api/collection/{collectionItemId}/increment");
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var updatedItem = await response.Content.ReadFromJsonAsync<CollectionItem>();
        return updatedItem?.Quantity ?? 1;
    }

    public async Task<int> DecrementQuantityAsync(int collectionItemId)
    {
        using HttpRequestMessage request = await CreateAuthorizedRequestAsync(HttpMethod.Post, $"{BaseUrl}/api/collection/{collectionItemId}/decrement");
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var remainingQuantity = await response.Content.ReadFromJsonAsync<int>();
        return remainingQuantity;
    }
}