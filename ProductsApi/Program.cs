// Docker Layer Caching - Test 1
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Products API is running!");

app.MapGet("/health/db", async (IConfiguration configuration) =>
{
    var connectionString =
        configuration.GetConnectionString("DefaultConnection");

    try
    {
        await using var connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        await using var command =
            new SqlCommand("SELECT @@VERSION", connection);

        var version = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            Status = "Connected",
            Database = "ProductsDb",
            SqlServerVersion = version
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: 503
        );
    }
});

app.Run();
