using GameStore.Api.Data;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddGameStoreDb();

var app = builder.Build();

app.MigrateDb();
app.MapGameEndpoints();
app.MapCartEndpoints();

app.Run();

