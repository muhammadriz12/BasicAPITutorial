using BasicAPITutorial;
using BasicAPITutorial.Data;
using BasicAPITutorial.Dtos;
using BasicAPITutorial.EndPoints;

var builder = WebApplication.CreateBuilder(args);


var connString = builder.Configuration.GetConnectionString("GameStore");

//dependency injection
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();
app.MapGamesEndpoints();


app.MigrationDb();

app.Run();
