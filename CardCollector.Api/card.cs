
namespace CardCollector.Api;

public class Card
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string SetCode { get; set; } = "";
    public string SetNumber { get; set; } = "";
    public string? FrontSmallImageURL { get; set; }
    public string? FrontNormalImageURL { get; set; }
    public string? FrontLargeImageURL { get; set; }
    public string? BackSmallImageURL { get; set; }
    public string? BackNormalImageURL { get; set; }
    public string? BackLargeImageURL { get; set; }
}
