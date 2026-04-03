namespace GameStore.Model;

public class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }  
    public required string Developer { get; set; }
     public required string Publisher { get; set; }
    public required DateTime ReleaseDate { get; set; }
     public List<Game> Games { get; set; } = new List<Game>();
}
