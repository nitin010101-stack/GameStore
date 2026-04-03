using GameStore.Data;
using GameStore.Dtos;
using System.Runtime.CompilerServices;

namespace GameStore.Endpoints;

public static class GamesEndPoint {
    const string GetGameEndpointName = "GetGame";

    private static readonly List<GameDto> games = [
        new GameDto(1, "The Legend of Zelda: Breath of the Wild", "Action-Adventure", 59.99m, new DateTime(2017, 3, 3), "Nintendo", "Nintendo"),
        new GameDto(2, "God of War", "Action-Adventure", 49.99m, new DateTime(2018, 4, 20), "Santa Monica Studio", "Sony Interactive Entertainment"),
        new GameDto(3, "Red Dead Redemption 2", "Action-Adventure", 59.99m, new DateTime(2018, 10, 26), "Rockstar Games", "Rockstar Games"),
        new GameDto(4, "The Witcher 3: Wild Hunt", "Action RPG", 39.99m, new DateTime(2015, 5, 19), "CD Projekt Red", "CD Projekt"),
        new GameDto(5, "Minecraft", "Sandbox", 26.95m, new DateTime(2011, 11, 18), "Mojang Studios", "Mojang Studios"),
        new GameDto(6, "Cyberpunk 2077", "Action RPG", 59.99m, new DateTime(2020, 12, 10), "CD Projekt Red", "CD Projekt"),
        new GameDto(7, "Hades", "Rogue-like", 24.99m, new DateTime(2020, 9, 17), "Supergiant Games", "Supergiant Games"),
        new GameDto(8, "Among Us", "Party", 4.99m, new DateTime(2018, 6, 15), "InnerSloth", "InnerSloth"),
        new GameDto(9, "Animal Crossing: New Horizons", "Simulation", 59.99m, new DateTime(2020, 3, 20), "Nintendo", "Nintendo"),
        new GameDto(10, "Doom Eternal", "First-Person Shooter", 59.99m, new DateTime(2020, 3, 20), "id Software", "Bethesda Softworks")
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        group.MapGet("/", () => games);
        group.MapGet("/{id}", (int id) => {
            var game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        } )
            .WithName(GetGameEndpointName);
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            if (string.IsNullOrEmpty(newGame.Name))
            {
                return Results.BadRequest("Game name is required.");    
            }
            GameDto game = new GameDto(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate,
                newGame.Developer,
                newGame.Publisher
            );
            games.Add(game);
            return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id}, game);
        });
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);
            if(index == -1)
            {
                return Results.NotFound();
            }
            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate,
                updatedGame.Developer,
                updatedGame.Publisher
            );
            return Results.NoContent();
        });
        group.MapDelete("/{id}", (int id) =>
        {
           games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });
    }
}


