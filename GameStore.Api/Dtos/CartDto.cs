namespace GameStore.Api.Dtos;

public record CartDto (
  int Id,
  int GameId,
  int Quantity
);