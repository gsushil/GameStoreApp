using System;
using GameStore.Api.Data;

namespace GameStore.Api.Features.Games.UpdateGame;

public static class UpdateGameEndpoint
{

    public static void MapUpdateGame(this IEndpointRouteBuilder app)
    {
        //PUT /games/
        app.MapPut("/{id}", (Guid id, UpdateGameDto gameDto,GameStoreContext dbcontext) =>
        {
            var existingGame = dbcontext.Games.Find(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            existingGame.Name = gameDto.Name;
            existingGame.GenreId = gameDto.GenreId;
            existingGame.Price = gameDto.Price;
            existingGame.RelaseDate = gameDto.ReleaseDate;
            existingGame.Description = gameDto.Description;

            dbcontext.SaveChanges();

            return Results.NoContent();

        })
        .WithParameterValidation();
    }

}
