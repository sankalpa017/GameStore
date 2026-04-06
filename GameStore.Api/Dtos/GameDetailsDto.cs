namespace GameStore.Api.Dtos;

public record GameDetalisDto(
  int Id,
  string Name,
  int GenreId,
  decimal Price,
  DateOnly ReleaseDate
);