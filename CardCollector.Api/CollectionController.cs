namespace CardCollector.Api;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CollectionController(ICollectionService collectionService) : ControllerBase
{
    private string? GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    [HttpGet]
    public async Task<ActionResult<List<CollectionItem>>> GetCollection()
    {
        string? userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        List<CollectionItem> items = await collectionService.GetCollectionAsync(userId);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<CollectionItem>> AddToCollection([FromBody] CollectionItem item)
    {
        string? userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        CollectionItemResult result = await collectionService.AddToCollectionAsync(userId, item);

        return result.Status switch
        {
            CollectionActionStatus.BadRequest => BadRequest(result.ErrorMessage ?? "Invalid request."),
            CollectionActionStatus.Ok when result.Item is not null => Ok(result.Item),
            _ => BadRequest()
        };
    }

    [HttpPost("{id}/increment")]
    public async Task<ActionResult<CollectionItem>> IncrementQuantity(int id)
    {
        string? userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        CollectionItemResult result = await collectionService.IncrementQuantityAsync(userId, id);

        return result.Status switch
        {
            CollectionActionStatus.NotFound => NotFound(),
            CollectionActionStatus.Forbidden => Forbid(),
            CollectionActionStatus.Ok when result.Item is not null => Ok(result.Item),
            _ => BadRequest()
        };
    }

    [HttpPost("{id}/decrement")]
    public async Task<ActionResult<int>> DecrementQuantity(int id)
    {
        string? userId = GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        DecrementResult result = await collectionService.DecrementQuantityAsync(userId, id);

        return result.Status switch
        {
            CollectionActionStatus.NotFound => NotFound(),
            CollectionActionStatus.Forbidden => Forbid(),
            CollectionActionStatus.Ok => Ok(result.Quantity),
            _ => BadRequest()
        };
    }
}