namespace CardCollector.Api;

using Microsoft.EntityFrameworkCore;

public class CollectionService(AppDbContext context) : ICollectionService
{
    public async Task<List<CollectionItem>> GetCollectionAsync(string userId)
    {
        return await context.Collection
            .Include(i => i.Card)
            .Where(i => i.UserID == userId)
            .ToListAsync();
    }

    public async Task<CollectionItemResult> AddToCollectionAsync(string userId, CollectionItem item)
    {
        if (item == null || item.CardID == Guid.Empty)
        {
            return new CollectionItemResult(CollectionActionStatus.BadRequest, ErrorMessage: "CardID is required.");
        }

        int amountToAdd = item.Quantity > 0 ? item.Quantity : 1;

        CollectionItem? existing = await context.Collection
            .Include(i => i.Card)
            .FirstOrDefaultAsync(i => i.UserID == userId && i.CardID == item.CardID);

        if (existing != null)
        {
            existing.Quantity += amountToAdd;
            await context.SaveChangesAsync();
            return new CollectionItemResult(CollectionActionStatus.Ok, Item: existing);
        }

        item.UserID = userId;
        item.Card = null;
        item.Quantity = amountToAdd;

        context.Collection.Add(item);
        await context.SaveChangesAsync();

        await context.Entry(item).Reference(i => i.Card).LoadAsync();
        return new CollectionItemResult(CollectionActionStatus.Ok, Item: item);
    }

    public async Task<CollectionItemResult> IncrementQuantityAsync(string userId, int id)
    {
        CollectionItem? item = await context.Collection
            .Include(i => i.Card)
            .FirstOrDefaultAsync(i => i.ID == id);

        if (item == null)
        {
            return new CollectionItemResult(CollectionActionStatus.NotFound);
        }

        if (item.UserID != userId)
        {
            return new CollectionItemResult(CollectionActionStatus.Forbidden);
        }

        item.Quantity += 1;
        await context.SaveChangesAsync();

        return new CollectionItemResult(CollectionActionStatus.Ok, Item: item);
    }

    public async Task<DecrementResult> DecrementQuantityAsync(string userId, int id)
    {
        CollectionItem? item = await context.Collection
            .FirstOrDefaultAsync(i => i.ID == id);

        if (item == null)
        {
            return new DecrementResult(CollectionActionStatus.NotFound);
        }

        if (item.UserID != userId)
        {
            return new DecrementResult(CollectionActionStatus.Forbidden);
        }

        item.Quantity -= 1;

        if (item.Quantity <= 0)
        {
            context.Collection.Remove(item);
            await context.SaveChangesAsync();
            return new DecrementResult(CollectionActionStatus.Ok, Quantity: 0);
        }

        await context.SaveChangesAsync();
        return new DecrementResult(CollectionActionStatus.Ok, Quantity: item.Quantity);
    }
}