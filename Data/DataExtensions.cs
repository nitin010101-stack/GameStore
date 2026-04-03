using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using GameStore.Model;
using Microsoft.Extensions.DependencyInjection;

namespace GameStore.Data;

public static class DataExtensions
{
   
    private static readonly List<Action<IServiceProvider>> _seedActions = new();

    public static DbContextOptionsBuilder UseSeeding(this DbContextOptionsBuilder builder, Action<GameStoreContext, IServiceProvider?> seeder)
    {
        _seedActions.Add(sp =>
        {
            using var scope = sp.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
            seeder(ctx, scope.ServiceProvider);
        });

        return builder;
    }

    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();

        // run any registered seed actions
        foreach (var action in _seedActions)
        {
            action(app.Services);
        }
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("GameStore");
        builder.Services.AddScoped<GameStoreContext>();
        builder.Services.AddDbContext<GameStoreContext>(options =>
            options.UseSqlite(connString).UseSeeding((context, _) =>
            {
                if (!context.Genres.Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Action-Adventure", Description = "Games that combine elements of action and adventure genres.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "Action RPG", Description = "Games that combine elements of action and role-playing games.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "Sandbox", Description = "Games that allow players to explore and interact with an open world.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "Rogue-like", Description = "Games that feature procedurally generated levels and permadeath.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "Party", Description = "Games designed for multiplayer social interaction.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "Simulation", Description = "Games that simulate real-world activities or systems.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow },
                        new Genre { Name = "First-Person Shooter", Description = "Games that focus on gun and projectile weapon-based combat through a first-person perspective.", Developer = "Various", Publisher = "Various", ReleaseDate = DateTime.UtcNow }
                    );
                    context.SaveChanges();
                }
            })
        );
    }
}
