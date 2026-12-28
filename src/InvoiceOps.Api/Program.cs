using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var config = builder.Configuration;
var connection = new NpgsqlConnectionStringBuilder
{
    Host = "127.0.0.1",
    Port = config.GetValue("POSTGRES_PORT", 5432),
    Username = config["POSTGRES_USER"],
    Password = config["POSTGRES_PASSWORD"],
    Database = config["POSTGRES_DB"],
    Timeout = 3,
    CommandTimeout = 3
};
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connection.ConnectionString));
var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "running" }));
app.MapGet("/health/ready", async (NpgsqlDataSource db, CancellationToken token) =>
{
    try
    {
        await using var command = db.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync(token);
        return Results.Ok(new { status = "ready" });
    }
    catch (Exception ex) when (ex is NpgsqlException or TimeoutException)
    {
        return Results.Json(new { status = "unavailable" }, statusCode: 503);
    }
}).Produces(503);
app.Run();
