namespace GameStore.Api.Dtos;

public record CreateCartDto(
  int GameId,
  int Quantity
);
