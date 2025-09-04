using BasicAPITutorial.Data;
using BasicAPITutorial.Dtos;
using BasicAPITutorial.Entities;
using BasicAPITutorial.Mapping;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicAPITutorial.EndPoints;

public static class GamesEndpoint
{
    const string GetGameEndpointName = "GetGame";


    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {

        var group = app.MapGroup("games");
        // GET Games
        group.MapGet("/", (GameStoreContext dbContext) =>
        dbContext.Games.Include(game => game.Genre).
        Select(game => game.ToGameDetailsDto()).AsNoTracking());
        //GET by Id using lembda expression
        group.MapGet("/{id}", (int id, GameStoreContext dbContext) =>
        {
            Game? game = dbContext.Games.Find(id);
            return game is null ?
            Results.NotFound() : Results.Ok(game.ToGameDetailsDto);
        })

        .WithName(GetGameEndpointName); //lembda exression(LINQ)

        //POST: Creation of new games
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = newGame.ToEntity();

            game.Genre = dbContext.Genres.Find(newGame.GenreId);

            dbContext.Games.Add(game);
            dbContext.SaveChanges();

            return Results.CreatedAtRoute(
                GetGameEndpointName, new { id = game.Id },
                game.ToGameDetailsDto());
        });

        // PUT: Update the results
        _ = group.MapPut("/{id}", (int id, UpdateGameDto updateGameDto, GameStoreContext dbContext) =>
        {
            var existingGame = dbContext.Games.Find(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }
            dbContext.Entry(existingGame)
           .CurrentValues.
           SetValues(updateGameDto.ToEntity(id));
            dbContext.SaveChanges();

            return Results.NoContent();

        });
        //DELETE operation
        group.MapDelete("/{id}", (int id, GameStoreContext dbContext) =>
        {
            dbContext.Games.Where(game => game.Id == id).ExecuteDelete();
            return Results.NoContent();
        });
        return group; /// group use wtih MapGroup and also use RouteBuilder in the class
    }
}

