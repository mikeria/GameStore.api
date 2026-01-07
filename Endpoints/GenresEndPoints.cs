using System;
using GameStore.api.Data;
using GameStore.api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.api.Endpoints;

public static class GenresEndPoints
{
    public static RouteGroupBuilder MapGenresEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("genres").WithParameterValidation();
        group.MapGet("/", async (GameStoreContext dbContext) =>
        await dbContext.Genre.Select(genre => genre.ToDto()).AsNoTracking().ToListAsync()
        );
        return group;
    }
}
