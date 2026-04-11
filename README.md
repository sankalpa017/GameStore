# GameStore Web App
#### Video Demo:  https://youtu.be/guNN5N1Blek
#### Description: 

This is a full-stack e-commerce web application for a game store, built with ASP.NET Core Minimal API for the backend and React.js for the frontend. The application allows users to browse games, add them to a shopping cart, and manage cart items. Below is a detailed explanation of all files, their implementations, and the data structures chosen.

### Project Architecture Overview

The application follows a layered architecture:
- **Backend**: ASP.NET Core Minimal API with Entity Framework Core and SQLite database
- **Frontend**: React.js application built with Vite, using React Router for navigation
- **Database**: SQLite with Entity Framework Core migrations
- **Communication**: RESTful API endpoints with Axios for HTTP requests

### Backend Implementation (GameStore.Api)

#### Program.cs
```csharp
using GameStore.Api.Data;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddGameStoreDb();

var app = builder.Build();

app.MigrateDb();
app.MapGameEndpoints();
app.MapCartEndpoints();

app.Run();
```
This is the entry point of the ASP.NET Core application. It uses the minimal API approach introduced in .NET 6+. The `AddGameStoreDb()` extension method configures Entity Framework Core with SQLite, and `MigrateDb()` applies any pending database migrations on startup. The application maps game and cart endpoints using extension methods.

#### Data Layer

**DataExtension.cs**
```csharp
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
      // Seeding logic for Genres and Games
    }));
  }
}
```
This static class contains extension methods for database setup. `MigrateDb()` applies EF Core migrations to ensure the database schema is up-to-date. `AddGameStoreDb()` configures SQLite as the database provider and includes data seeding to populate initial genres and games.

**GameStoreContext.cs**
```csharp
using GameStore.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public class GameStoreContext (DbContextOptions<GameStoreContext> options) : DbContext (options)
{
  public DbSet<Game> Games => Set<Game>();
  public DbSet<Genre> Genres => Set<Genre>();
  public DbSet<CartItem> CartItems => Set<CartItem>();
}
```
This is the Entity Framework Core DbContext class that defines the database schema. It uses the modern C# constructor syntax and exposes DbSets for the three main entities: Games, Genres, and CartItems.

#### Data Models

**Game.cs**
```csharp
namespace GameStore.Api.Model;

public class Game
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public Genre? Genre { get; set; }
  public int GenreId { get; set; }
  public decimal Price { get; set; }
  public DateOnly ReleaseDate { get; set; }
}
```
The Game entity represents a video game in the store. It has:
- `Id`: Primary key (auto-incremented integer)
- `Name`: Required string for the game title
- `Genre`: Navigation property to the associated Genre
- `GenreId`: Foreign key to Genre table
- `Price`: Decimal for monetary value
- `ReleaseDate`: DateOnly struct for release date (modern .NET type)

**Genre.cs**
```csharp
namespace GameStore.Api.Model;

public class Genre
{
  public int Id { get; set; }
  public required string Name { get; set; }
}
```
Simple entity for game genres with Id and Name properties.

**CartItem.cs**
```csharp
namespace GameStore.Api.Model;

public class CartItem
{
  public int Id { get; set; }
  public Game? Game {get; set;}
  public int GameId { get; set; }
  public int Quantity { get; set; }
}
```
Represents items in the shopping cart. Links to Game via GameId and stores quantity.

#### Data Transfer Objects (DTOs)

DTOs are used to shape data for API responses, separating internal models from external contracts.

**GameDto.cs**
```csharp
namespace GameStore.Api.Dtos;

public record GameDto(
  int Id,
  string Name,
  string Genre,
  decimal Price,
  DateOnly ReleaseDate
);
```
Used for listing games. Includes genre name as string instead of navigation property.

**GameDetailsDto.cs**
```csharp
namespace GameStore.Api.Dtos;

public record GameDetalisDto(
  int Id,
  string Name,
  int GenreId,
  decimal Price,
  DateOnly ReleaseDate
);
```
Used for individual game details, includes GenreId for potential updates.

**CartDto.cs**
```csharp
namespace GameStore.Api.Dtos;

public record CartDto (
  int Id,
  int GameId,
  int Quantity
);
```
Basic cart item representation.

**CartDetailsDto.cs**
```csharp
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
```
Detailed cart item with full game information for checkout display.

**CreateCartDto.cs**
```csharp
namespace GameStore.Api.Dtos;

public record CreateCartDto(
  int GameId,
  int Quantity
);
```
For creating new cart items.

**UpdateCartDto.cs**
```csharp
namespace GameStore.Api.Dtos;

public record UpdateCartDto(
  int Id,
  int Quantity
);
```
For updating cart item quantities.

#### API Endpoints

**GameEndpoints.cs**
Contains all REST API endpoints using ASP.NET Core Minimal API routing.

**Games Endpoints:**
- `GET /games`: Returns list of all games with genre information
- `GET /games/{id}`: Returns details of a specific game

**Cart Endpoints:**
- `POST /cart`: Creates new cart item
- `PUT /cart`: Updates cart item quantity (supports both add and replace modes)
- `GET /cart`: Returns cart items (with optional expansion for full game details)
- `DELETE /cart/{id}`: Removes item from cart

The endpoints use EF Core queries with proper includes for navigation properties and AsNoTracking for read-only operations.

#### Database Migrations

The initial migration creates three tables:
- **Genres**: Id (PK), Name
- **Games**: Id (PK), Name, GenreId (FK), Price, ReleaseDate
- **CartItems**: Id (PK), GameId, Quantity

Foreign key constraints ensure data integrity.

### Frontend Implementation (GameStore.Client)

#### package.json
Defines dependencies including React 19, React Router 7, Axios for HTTP requests, and Vite for build tooling.

#### main.jsx
```jsx
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router';
import './index.css'
import App from './App.jsx'

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>,
)
```
Entry point that sets up React with routing.

#### App.jsx
Main component managing global cart state. Uses React hooks:
- `useState` for cart state
- `useEffect` to load cart on mount
- Routes for HomePage and CheckoutPage

#### HomePage.jsx
Combines Header and ProductsGrid components.

#### ProductsGrid.jsx
Fetches games from API and renders Game components. Uses useEffect to load data on mount.

#### Game.jsx
Individual game card component with:
- Game information display
- Quantity selector (1-10)
- Add to cart functionality
- Visual feedback for successful additions
- Smart cart logic: updates existing items or creates new ones

#### Header.jsx
Navigation header with:
- Logo link to home
- Cart icon with item count
- Navigation to checkout page

#### CheckoutPage.jsx
Cart checkout page with:
- Header with cart count
- CartItemDetails components for each item
- Empty cart message with navigation back to products

#### CartItemDetails.jsx
Cart item management component with:
- Item display
- Inline quantity editing
- Update/save functionality
- Delete functionality

### Data Structures and Design Decisions

1. **Database Schema**: SQLite with normalized tables (Games, Genres, CartItems) using foreign keys for referential integrity.

2. **Entity Framework Core**: Chosen for ORM to simplify database operations and migrations.

3. **DTO Pattern**: Separates internal models from API contracts, allowing flexible response shaping.

4. **Minimal API**: Modern ASP.NET Core approach for cleaner, more focused endpoint definitions.

5. **React Hooks**: useState and useEffect for state management and side effects.

6. **React Router**: Client-side routing for single-page application experience.

7. **Axios**: HTTP client for API communication with clean promise-based syntax.

8. **Component Composition**: Modular React components following separation of concerns.

This implementation demonstrates modern web development practices with clean architecture, proper data modeling, and user-friendly interfaces. The backend provides a robust REST API while the frontend offers an intuitive shopping experience.

