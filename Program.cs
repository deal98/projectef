using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using projectef;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<TareasContext>(p => p.UseInMemoryDatabase("TareasDB"));
// CORREGIDO - AddSqlServer NO existe, se usa UseSqlServer
builder.Services.AddSqlServer<TareasContext>(builder.Configuration.GetConnectionString("cnTareas"));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/dbconexion", async ([FromServices] TareasContext dbContext) =>
{
    // Esto CREA la base de datos si no existe
    await dbContext.Database.EnsureCreatedAsync();

    return Results.Ok("Base de datos creada/verificada correctamente");
});

app.Run();