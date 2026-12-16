namespace CardCollector.Api.Tests;

using CardCollector.Api;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CollectionServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddToCollectionAsync_EmptyCardId_ReturnsBadRequest()
    {
        using var context = CreateDbContext();
        var service = new CollectionService(context);

        var item = new CollectionItem { CardID = Guid.Empty, Quantity = 1 };
        var result = await service.AddToCollectionAsync("user-1", item);

        Assert.Equal(CollectionActionStatus.BadRequest, result.Status);
    }
}