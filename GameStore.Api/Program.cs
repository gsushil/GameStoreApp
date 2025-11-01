
using System.ComponentModel.DataAnnotations;
using GameStore.Api.Data;
using GameStore.Api.Features.Genres;
using GameStore.Api.Features.Games;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);


var connString = builder.Configuration.GetConnectionString("GameStore");


//REGISTER services here

/*


*/

/*builder.Services.AddDbContext<GameStoreContext>(
        options => options.UseSqlite(connString)
);*/

builder.Services.AddSqlite<GameStoreContext>(connString);

builder.Services.AddSingleton<GameStoreData>();
builder.Services.AddTransient<GameDataLogger>();



var app = builder.Build();

app.InitializeDB();
//GameStoreData data = new();

app.MapGames();

app.MapGenres();

app.Run();

public record GameDetailsDto(Guid Id,
                            String? Name,
                            Guid GeneId,
                            Decimal Price,
                            DateOnly ReleaseData,
                            string Description);



public record CreateGameDto(
        [Required]
        [StringLength(50)]
        string Name,
        Guid GenreId,
        [Range(1,100)]
        decimal Price,
        DateOnly ReleaseDate,
        [Required] [StringLength(500)]
        string Description
);





