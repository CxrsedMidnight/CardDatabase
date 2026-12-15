namespace CardCollector.Api;

public enum CollectionActionStatus
{
    Ok,
    BadRequest,
    NotFound,
    Forbidden
}

public record CollectionItemResult(
    CollectionActionStatus Status,
    CollectionItem? Item = null,
    string? ErrorMessage = null);

public record DecrementResult(
    CollectionActionStatus Status,
    int Quantity = 0,
    string? ErrorMessage = null);

public interface ICollectionService
{
    Task<List<CollectionItem>> GetCollectionAsync(string userId);
    Task<CollectionItemResult> AddToCollectionAsync(string userId, CollectionItem item);
    Task<CollectionItemResult> IncrementQuantityAsync(string userId, int id);
    Task<DecrementResult> DecrementQuantityAsync(string userId, int id);
}