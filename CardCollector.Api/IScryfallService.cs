namespace CardCollector.Api;

public interface IScryfallService
{
    Task<List<string>> GetCardSuggestions(string query);
    Task<ScryfallCard?> GetCardByName(string name);
    Task<ScryfallCard?> GetCardBySetAndNumber(string set, string collectorNumber);
    Task<List<ScryfallCard>> SearchCards(string query);
}