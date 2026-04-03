namespace GameStore.Model;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public Genre? genre { get; set; }
    public int GenreId { get; set; }
    public Decimal Price { get; set; }  
    public required string Description { get; set; }
    public required string Developer { get; set; }
     public required string Publisher { get; set; }
    public required DateTime ReleaseDate { get; set; }  
}
