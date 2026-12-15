namespace CardCollector.Api;
public class CollectionItem
{
    public int ID {get; set;}
    public Guid CardID {get; set;}
    public Card? Card {get; set;}
    public int Quantity {get; set;} = 1;
    public string UserID {get; set;} = "";  
}