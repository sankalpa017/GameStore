using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GameEndpoints
{ 

  const string GetGameEndPointName = "GetGameEndpointName";
  public static void MapGameEndpoints (this WebApplication app)
  {
    var group = app.MapGroup("/games");

    group.MapGet("/", async (GameStoreContext dbContext) => await dbContext.Games
                .Include(game => game.Genre)
                .Select(game => new GameDto (
                  game.Id,
                  game.Name,
                  game.Genre!.Name,
                  game.Price,
                  game.ReleaseDate
                ))
                .AsNoTracking()
                .ToListAsync()
    );

    group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
    {
      var game = dbContext.Games.Find(id);

      if (game is not null)
      {
        var newGame = new GameDetalisDto(
          game.Id,
          game.Name,
          game.GenreId,
          game.Price,
          game.ReleaseDate
        );

        return Results.Ok(newGame);
      }
      else
      {
        return Results.NotFound();
      }
      
    })
    .WithName(GetGameEndPointName);
  }

  public static void MapCartEndpoints (this WebApplication app)
  {
    var group = app.MapGroup("/cart");

    group.MapPost("/", async (CreateCartDto cartDto, GameStoreContext dbContext) =>
    {
      CartItem cartItem = new ()
      {
        GameId = cartDto.GameId,
        Quantity = cartDto.Quantity
      };

      dbContext.CartItems.Add(cartItem);
      await dbContext.SaveChangesAsync();

      var cartSummary = new CartDto(
        cartItem.Id,
        cartItem.GameId,
        cartItem.Quantity
      );

      return Results.CreatedAtRoute(GetGameEndPointName, new { id = cartSummary.Id }, cartSummary);
    });

    group.MapPut("/", async (bool? replace, UpdateCartDto cartDto, GameStoreContext dbContext) =>
    {
      CartItem? cartItem = await dbContext.CartItems.FindAsync(cartDto.Id);

      if (cartItem is null) return Results.NotFound();

      if (replace == true)
      {
        cartItem.Quantity = cartDto.Quantity;
      }
      else
      {
        cartItem.Quantity += cartDto.Quantity;
      }
      
      await dbContext.SaveChangesAsync();

      return Results.NoContent();

    });

    group.MapGet("/", async (string? expand, GameStoreContext dbContext) =>
    {
      if (expand == "game")
      {
        return Results.Ok(await dbContext.CartItems
                    .Include(cartItem => cartItem.Game)
                    .ThenInclude(g => g!.Genre)
                    .Select(cartItem => new CartDetailsDto(
                      cartItem.Id,
                      cartItem.Quantity,
                      cartItem.Game!.Id,
                      cartItem.Game!.Name,
                      cartItem.Game!.Genre!.Name,
                      cartItem.Game!.Price,
                      cartItem.Game!.ReleaseDate
                    ))
                    .AsNoTracking()
                    .ToListAsync());
      }

      return Results.Ok( await dbContext.CartItems
        .Select(cartItem => new CartDto(
          cartItem.Id, 
          cartItem.GameId, 
          cartItem.Quantity))
        .AsNoTracking()
        .ToListAsync()
      );
    });

    group.MapDelete("/{id}", async( int id, GameStoreContext dbContext) =>
    {
      var game = dbContext.CartItems.Find(id);
      
      if (game is null) return Results.NotFound();

      dbContext.Remove(game);

      await dbContext.SaveChangesAsync();

      return Results.NoContent();
    });
  }
}
