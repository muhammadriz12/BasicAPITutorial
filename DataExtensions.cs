using System;
using BasicAPITutorial.Data;
using Microsoft.EntityFrameworkCore;

namespace BasicAPITutorial;

public static class DataExtensions
{
    public static void MigrationDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }
}
