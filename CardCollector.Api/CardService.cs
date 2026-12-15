namespace CardCollector.Api;
using Microsoft.EntityFrameworkCore;

public class CardService : ICardService
{
    private readonly AppDbContext _context;
    private readonly IScryfallService _scryfallClient;

    public CardService(AppDbContext context, IScryfallService scryfallClient)
    {
        _context = context;
        _scryfallClient = scryfallClient;
    }

    public async Task<List<Card>> GetAllCards()
    {
        return await _context.Cards.ToListAsync();
    }

    public async Task<List<Card>> GetCardsByName(string name)
    {
        try
        {
            var scryfallCards = await _scryfallClient.SearchCards(name); //Step 1: Always ask Scryfall for every card matching this name

            if (scryfallCards.Count > 0)
            {
                //Step 2: Which of these printings do we already have in our database?
                var names = scryfallCards.Select(c => c.Name).Distinct().ToList();

                var existing = await _context.Cards
                    .Where(c => names.Contains(c.Name))
                    .Select(c => new { c.SetCode, c.SetNumber })
                    .ToListAsync();

                var existingKeys = existing
                    .Select(c => (c.SetCode, c.SetNumber))
                    .ToHashSet();

                //Step 3: Convert only the printings that are missing from our database
                var newCards = scryfallCards
                    .Where(c => !existingKeys.Contains((c.SetCode, c.SetNumber)))
                    .Select(ConvertToDatabaseCard)
                    .ToList();

                //Step 4: Save the new cards in MySQL
                if (newCards.Count > 0)
                {
                    _context.Cards.AddRange(newCards);
                    await _context.SaveChangesAsync();
                }
            }
        }
        catch (HttpRequestException)
        {
            //Scryfall is unreachable: fall back to whatever we already have
        }

        //Step 5: Return everything we have for this name, old and new
        return await _context.Cards.Where(card => card.Name.Contains(name)).ToListAsync();
    }

    private Card ConvertToDatabaseCard(ScryfallCard scryfallCard)
    {
        return new Card
        {
            Id = Guid.NewGuid(),
            Name = scryfallCard.Name,
            SetCode = scryfallCard.SetCode,
            SetNumber = scryfallCard.SetNumber,

            FrontSmallImageURL = scryfallCard.FrontImage?.Small,
            FrontNormalImageURL = scryfallCard.FrontImage?.Normal,
            FrontLargeImageURL = scryfallCard.FrontImage?.Large,
            BackSmallImageURL = scryfallCard.BackImage?.Small,
            BackNormalImageURL = scryfallCard.BackImage?.Normal,
            BackLargeImageURL = scryfallCard.BackImage?.Large
        };
    }
}