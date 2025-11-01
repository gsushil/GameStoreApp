using System;
using System.Runtime.CompilerServices;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void InitializeDB(this WebApplication app)
    {
        app.MigrateDb();
        app.seedDB();
    }
    
    private static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext? dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    private static void seedDB(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext? dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        if(!dbContext.Genres.Any())
        {
            dbContext.Genres.AddRange(
                new Genre { Name = "Fighting" },
                new Genre { Name = "Kids and Family" },
                new Genre { Name = "Racing" },
                new Genre { Name = "Roleplaying" }               
                );

            dbContext.SaveChanges();            
        }
        
    }

}
