namespace CardCollector.Api;
public interface ICardService
{
    Task<List<Card>> GetAllCards();
    Task<List<Card>> GetCardsByName(string name);
}