using ApiEmpleado.Data;
using ApiEmpleado.Models;
using ApiEmpleado.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=empleadosdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<EmpleadoDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

builder.WebHost.UseUrls("http://0.0.0.0:5001");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EmpleadoDbContext>();
    db.Database.Migrate();
    await SeedAsync(db);
}

var empleados = app.MapGroup("/empleados");

empleados.MapGet("/", async (IEmpleadoRepository repository) =>
{
    var items = await repository.GetAllAsync();
    return Results.Ok(items);
})
.WithName("GetEmpleados");

empleados.MapGet("/{id:int}", async (int id, IEmpleadoRepository repository) =>
{
    var empleado = await repository.GetByIdAsync(id);
    return empleado is not null ? Results.Ok(empleado) : Results.NotFound();
})
.WithName("GetEmpleadoById");

empleados.MapPost("/", async (EmpleadoRequest request, IEmpleadoRepository repository) =>
{
    var validationError = Validate(request);
    if (validationError is not null)
    {
        return Results.BadRequest(new { error = validationError });
    }

    var empleado = await repository.AddAsync(request);
    return Results.Created($"/empleados/{empleado.Id}", empleado);
})
.WithName("CreateEmpleado");

empleados.MapPut("/{id:int}", async (int id, EmpleadoRequest request, IEmpleadoRepository repository) =>
{
    var validationError = Validate(request);
    if (validationError is not null)
    {
        return Results.BadRequest(new { error = validationError });
    }

    var updated = await repository.UpdateAsync(id, request);
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
})
.WithName("UpdateEmpleado");

empleados.MapDelete("/{id:int}", async (int id, IEmpleadoRepository repository) =>
{
    var deleted = await repository.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteEmpleado");

app.Run();

static string? Validate(EmpleadoRequest request)
{
    if (string.IsNullOrWhiteSpace(request.Cedula))
    {
        return "La cédula es obligatoria.";
    }

    if (string.IsNullOrWhiteSpace(request.Nombres))
    {
        return "Los nombres son obligatorios.";
    }

    if (string.IsNullOrWhiteSpace(request.Apellidos))
    {
        return "Los apellidos son obligatorios.";
    }

    return null;
}

static async Task SeedAsync(EmpleadoDbContext db)
{
    if (await db.Empleados.AnyAsync())
    {
        return;
    }

    db.Empleados.AddRange(
        new Empleado { Cedula = "0102030405", Nombres = "Ana", Apellidos = "Ramirez" },
        new Empleado { Cedula = "1112131415", Nombres = "Luis", Apellidos = "Mendoza" }
    );

    await db.SaveChangesAsync();
}
