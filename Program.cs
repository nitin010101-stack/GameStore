using GameStore.Data;
using GameStore.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
builder.AddGameStoreDb();
var app = builder.Build();

app.MapGamesEndpoints();
app.MigrateDatabase();
app.Run();

