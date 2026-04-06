namespace GameStore.Api.Dtos;

public record CartDetailsDto(
  int Id,
  int Quantity,
  int GameId,
  string Name,
  string Genre,
  decimal Price,
  DateOnly ReleaseDate
);