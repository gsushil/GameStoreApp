using System;
using GameStore.Api.Data;
using GameStore.Api.Features.Games.Constants;
using GameStore.Api.Features.Genres;
using GameStore.Api.Models;

namespace GameStore.Api.Features.Games.CreateGame;

public static class CreateGameEndpoint
{
    public static void MapCreateGame(
        this IEndpointRouteBuilder app
    )
    {
        // POST /games
        app.MapPost("/", (CreateGameDto gameDto,
            GameStoreContext dbContext) =>
        {
            
            var game = new Game
            {
                Name = gameDto.Name,
                GenreId = gameDto.GenreId,
                Price = gameDto.Price,
                RelaseDate = gameDto.ReleaseDate,
                Description = gameDto.Description
            };

            dbContext.Games.Add(game);

            dbContext.SaveChanges();

            return Results.CreatedAtRoute(
                EndpointName.GetGame,
                new { id = game.Id },
                new GameDetailsDto(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.RelaseDate,
                    game.Description
                ));
        })
        .WithParameterValidation();
    }
}
