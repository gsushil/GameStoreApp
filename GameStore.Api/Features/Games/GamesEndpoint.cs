using System;
using GameStore.Api.Data;
using GameStore.Api.Features.Games.CreateGame;
using GameStore.Api.Features.Games.DeleteGame;
using GameStore.Api.Features.Games.GetGame;
using GameStore.Api.Features.Games.GetGames;
using GameStore.Api.Features.Games.UpdateGame;
using GameStore.Api.Features.Genres;
using Microsoft.AspNetCore.StaticAssets;

namespace GameStore.Api.Features.Games;

public static class GamesEndpoints
{
    public static void MapGames(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/games");
        group.MapGetGames();
        group.MapGetGame();
        group.MapCreateGame();
        group.MapUpdateGame();
        group.MapDeleteGame();
        //Get /genre
        //group.MapGetGenres(data);

    }

}
