namespace CardCollector.Api;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly ICardService _cardService;

    public CardsController(ICardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCards()
    {
        var cards = await _cardService.GetAllCards();

        return Ok(cards);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchCards([FromQuery] string name)
    {
        var cards = await _cardService.GetCardsByName(name);

        return Ok(cards);
    }
}