namespace GameStore.Api.Model;

public class CartItem
{
  public int Id { get; set; }
  public Game? Game {get; set;}
  public int GameId { get; set; }
  public int Quantity { get; set; }
}
