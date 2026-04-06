using GameStore.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtension
{
  public static void MigrateDb (this WebApplication app)
  {
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
    dbContext.Database.Migrate();
  }
  public static void AddGameStoreDb(this WebApplicationBuilder builder)
  {
    var connString = builder.Configuration.GetConnectionString("GameStore");
    builder.Services.AddSqlite<GameStoreContext>(connString, optionsAction: option => option.UseSeeding( (context, _) =>
    {
      if (!context.Set<Genre>().Any())
      {
         context.Set<Genre>().AddRange(
          new Genre { Name = "Action" },
          new Genre { Name = "Sports" },
          new Genre { Name = "RTG" },
          new Genre { Name = "Creativity"},
          new Genre { Name = "Kids"}
        ); 

        context.SaveChanges();
      }

      if (!context.Set<Game>().Any())
      {
        var actionId = context.Set<Genre>().First(g => g.Name == "Action").Id;
        var sportsId = context.Set<Genre>().First(g => g.Name == "Sports").Id;
        var kidsId = context.Set<Genre>().First(g => g.Name == "Kids").Id;
        var rtgId = context.Set<Genre>().First(g => g.Name == "RTG").Id;

         context.Set<Game>().AddRange(
          new Game
          {
            Name = "GTA V",
            GenreId = actionId,
            Price = 19.99M,
            ReleaseDate = new DateOnly(2012, 9, 12)
          },
          new Game
          {
            Name = "FIFA 19",
            GenreId = sportsId,
            Price = 8.44M,
            ReleaseDate = new DateOnly(2018, 8, 18)
          },
          new Game
          {
            Name = "Subway Surfer",
            GenreId = kidsId,
            Price = 0.99M,
            ReleaseDate = new DateOnly(2020, 2, 7)
          },
          new Game
          {
            Name = "Clash of Clans",
            GenreId = rtgId,
            Price = 2.54M,
            ReleaseDate = new DateOnly(2011, 3, 9)
          }
        );

        context.SaveChanges();
      }
    }));
  }
}
