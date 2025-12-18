using Microsoft.EntityFrameworkCore;
using ParcialProgramacion.Api.Data;
using ParcialProgramacion.Api.Dtos;
using ParcialProgramacion.Api.Models;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Forzar puerto para evitar conflictos locales (ajusta si usas otro)
builder.WebHost.UseUrls("http://localhost:5001");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                        ?? "Server=localhost;Database=BdBarbberia;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
    options.UseSqlServer(connectionString);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapGet("/", () => Results.Redirect("/swagger"));

// Tipo de corte CRUD
app.MapGet("/api/tiposdecorte", async (AppDbContext db) =>
{
    var data = await db.TiposDeCorte
        .Select(t => new TipoDeCorteDto(t.IdTipoDeCorte, t.Nombre, t.PrecioServicio))
        .ToListAsync();
    return Results.Ok(data);
});

app.MapGet("/api/tiposdecorte/{id:int}", async (int id, AppDbContext db) =>
{
    var tipo = await db.TiposDeCorte.FindAsync(id);
    return tipo is null
        ? Results.NotFound()
        : Results.Ok(new TipoDeCorteDto(tipo.IdTipoDeCorte, tipo.Nombre, tipo.PrecioServicio));
});

app.MapPost("/api/tiposdecorte", async (TipoDeCorteCreateUpdateDto dto, AppDbContext db) =>
{
    var validation = ValidateTipoDeCorte(dto);
    if (validation is not null) return validation;

    var entity = new TipoDeCorte { Nombre = dto.TipoDeCorte.Trim(), PrecioServicio = dto.PrecioServicio };
    db.TiposDeCorte.Add(entity);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tiposdecorte/{entity.IdTipoDeCorte}", new TipoDeCorteDto(entity.IdTipoDeCorte, entity.Nombre, entity.PrecioServicio));
});

app.MapPut("/api/tiposdecorte/{id:int}", async (int id, TipoDeCorteCreateUpdateDto dto, AppDbContext db) =>
{
    var validation = ValidateTipoDeCorte(dto);
    if (validation is not null) return validation;

    var entity = await db.TiposDeCorte.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.Nombre = dto.TipoDeCorte.Trim();
    entity.PrecioServicio = dto.PrecioServicio;
    await db.SaveChangesAsync();
    return Results.Ok(new TipoDeCorteDto(entity.IdTipoDeCorte, entity.Nombre, entity.PrecioServicio));
});

app.MapDelete("/api/tiposdecorte/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.TiposDeCorte.FindAsync(id);
    if (entity is null) return Results.NotFound();

    var isUsed = await db.Detalles.AnyAsync(d => d.IdTipoDeCorte == id);
    if (isUsed) return Results.BadRequest("No se puede eliminar: el tipo de corte está asociado a una venta.");

    db.TiposDeCorte.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Clientes CRUD
string[] docPermitidos = new[] { "DIN", "CUIT", "CUIL", "PAS", "PASAPORTE", "CI", "LE", "LC" };
Regex telefonoRegex = new(@"^[0-9+ \-]{6,50}$");

app.MapGet("/api/clientes", async (AppDbContext db) =>
{
    var data = await db.Clientes
        .Include(c => c.Localidad)
        .Select(c => new ClienteDto(
            c.IdCliente, c.TipoDoc, c.Documento, c.Apellido, c.Nombre, c.Domicilio,
            c.IdLocalidad, c.Localidad != null ? c.Localidad.LocalidadNombre : string.Empty,
            c.TelefonoFijo, c.TelefonoCelular, c.Facebook, c.Twitter))
        .ToListAsync();
    return Results.Ok(data);
});

app.MapGet("/api/clientes/{id:int}", async (int id, AppDbContext db) =>
{
    var c = await db.Clientes.Include(c => c.Localidad).FirstOrDefaultAsync(c => c.IdCliente == id);
    if (c is null) return Results.NotFound();
    return Results.Ok(new ClienteDto(
        c.IdCliente, c.TipoDoc, c.Documento, c.Apellido, c.Nombre, c.Domicilio,
        c.IdLocalidad, c.Localidad?.LocalidadNombre ?? string.Empty,
        c.TelefonoFijo, c.TelefonoCelular, c.Facebook, c.Twitter));
});

app.MapPost("/api/clientes", async (ClienteCreateUpdateDto dto, AppDbContext db) =>
{
    var validation = await ValidateClienteAsync(dto, db, docPermitidos, telefonoRegex);
    if (validation is IResult bad) return bad;

    var entity = MapCliente(dto);
    db.Clientes.Add(entity);
    await db.SaveChangesAsync();
    return Results.Created($"/api/clientes/{entity.IdCliente}", entity);
});

app.MapPut("/api/clientes/{id:int}", async (int id, ClienteCreateUpdateDto dto, AppDbContext db) =>
{
    var validation = await ValidateClienteAsync(dto, db, docPermitidos, telefonoRegex);
    if (validation is IResult bad) return bad;

    var entity = await db.Clientes.FindAsync(id);
    if (entity is null) return Results.NotFound();

    UpdateCliente(entity, dto);
    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

app.MapDelete("/api/clientes/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.Clientes.FindAsync(id);
    if (entity is null) return Results.NotFound();
    var tieneVentas = await db.Ventas.AnyAsync(v => v.IdCliente == id);
    if (tieneVentas) return Results.BadRequest("No se puede eliminar: el cliente tiene ventas asociadas.");

    db.Clientes.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Reporte de clientes atendidos por día
app.MapGet("/api/reportes/clientes-por-dia", async (AppDbContext db) =>
{
    var data = await db.Ventas
        .GroupBy(v => v.FechaVenta.Date)
        .Select(g => new ClientesPorDiaDto(g.Key, g.Count()))
        .OrderBy(r => r.Fecha)
        .ToListAsync();
    return Results.Ok(data);
});

app.Run();

IResult? ValidateTipoDeCorte(TipoDeCorteCreateUpdateDto dto)
{
    if (string.IsNullOrWhiteSpace(dto.TipoDeCorte)) return Results.BadRequest("El tipo de corte es requerido.");
    if (dto.PrecioServicio <= 0) return Results.BadRequest("El precio debe ser mayor a cero.");
    return null;
}

async Task<IResult?> ValidateClienteAsync(ClienteCreateUpdateDto dto, AppDbContext db, string[] docsPermitidos, Regex telefonoRegex)
{
    if (!docsPermitidos.Contains(dto.TipoDoc.ToUpper()))
        return Results.BadRequest("Tipo de documento inválido. Debe ser DIN, CUIT, CUIL, PAS, CI, LE o LC.");

    var doc = dto.Documento.Trim();
    if (dto.TipoDoc is "CUIT" or "CUIL")
    {
        if (doc.Length != 11) return Results.BadRequest("CUIT/CUIL debe tener 11 caracteres.");
    }
    else
    {
        if (doc.Length is < 7 or > 8) return Results.BadRequest("Documento debe tener entre 7 y 8 caracteres.");
    }

    var localidadExiste = await db.Localidades.AnyAsync(l => l.IdLocalidad == dto.IdLocalidad);
    if (!localidadExiste) return Results.BadRequest("La localidad no existe.");

    if (!string.IsNullOrWhiteSpace(dto.TelefonoFijo) && !telefonoRegex.IsMatch(dto.TelefonoFijo))
        return Results.BadRequest("Formato de teléfono fijo inválido.");
    if (!string.IsNullOrWhiteSpace(dto.TelefonoCelular) && !telefonoRegex.IsMatch(dto.TelefonoCelular))
        return Results.BadRequest("Formato de teléfono celular inválido.");

    return null;
}

Cliente MapCliente(ClienteCreateUpdateDto dto) => new()
{
    TipoDoc = dto.TipoDoc.Trim().ToUpper(),
    Documento = dto.Documento.Trim(),
    Apellido = dto.Apellido.Trim(),
    Nombre = dto.Nombre.Trim(),
    Domicilio = dto.Domicilio,
    IdLocalidad = dto.IdLocalidad,
    TelefonoFijo = dto.TelefonoFijo,
    TelefonoCelular = dto.TelefonoCelular,
    Facebook = dto.Facebook,
    Twitter = dto.Twitter
};

void UpdateCliente(Cliente entity, ClienteCreateUpdateDto dto)
{
    entity.TipoDoc = dto.TipoDoc.Trim().ToUpper();
    entity.Documento = dto.Documento.Trim();
    entity.Apellido = dto.Apellido.Trim();
    entity.Nombre = dto.Nombre.Trim();
    entity.Domicilio = dto.Domicilio;
    entity.IdLocalidad = dto.IdLocalidad;
    entity.TelefonoFijo = dto.TelefonoFijo;
    entity.TelefonoCelular = dto.TelefonoCelular;
    entity.Facebook = dto.Facebook;
    entity.Twitter = dto.Twitter;
}
