namespace ParcialProgramacion.Api.Dtos;

public record TipoDeCorteCreateUpdateDto(string TipoDeCorte, decimal PrecioServicio);

public record TipoDeCorteDto(int IdTipoDeCorte, string TipoDeCorte, decimal PrecioServicio);
