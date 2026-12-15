
namespace CardCollector.Api;
using System.Text.Json.Serialization;

public class ScryfallCard
{
    private static readonly List<string> Layouts = new()
    {
        "transform", "modal_dfc", "reversible_card"
    };

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("layout")]
    public string Layout { get; set; } = "";

    [JsonPropertyName("set")]
    public string SetCode { get; set; } = "";

    [JsonPropertyName("collector_number")]
    public string SetNumber { get; set; } = "";

    [JsonPropertyName("image_uris")]
    public ImageUris? FrontImageUris { get; set; }

    [JsonPropertyName("card_faces")]
    public List<CardFace>? CardFaces { get; set; }

    public ImageUris? FrontImage
    {
        get
        {
            if (Layouts.Contains(Layout))
                return CardFaces?.FirstOrDefault()?.ImageUris;

            return FrontImageUris;
        }
    }

    public ImageUris? BackImage
    {
        get
        {
            if (Layouts.Contains(Layout))
                return CardFaces?.Skip(1).FirstOrDefault()?.ImageUris;

            return null;
        }
    }
}

public class CardFace
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("image_uris")]
    public ImageUris? ImageUris { get; set; }
}

public class ImageUris
{
    [JsonPropertyName("small")]
    public string? Small { get; set; }

    [JsonPropertyName("normal")]
    public string? Normal { get; set; }

    [JsonPropertyName("large")]
    public string? Large { get; set; }
}

public class CardNameSuggestions
{
    [JsonPropertyName("data")]
    public List<string> Data { get; set; } = new();
}

public class ScryfallSearchResult
{
    [JsonPropertyName("data")]
    public List<ScryfallCard> Data { get; set; } = new();

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_page")]
    public string? NextPage { get; set; }
}
