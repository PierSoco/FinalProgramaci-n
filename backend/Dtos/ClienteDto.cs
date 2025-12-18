namespace ParcialProgramacion.Api.Dtos;

public record ClienteCreateUpdateDto(
    string TipoDoc,
    string Documento,
    string Apellido,
    string Nombre,
    string? Domicilio,
    int IdLocalidad,
    string? TelefonoFijo,
    string? TelefonoCelular,
    string? Facebook,
    string? Twitter);

public record ClienteDto(
    int IdCliente,
    string TipoDoc,
    string Documento,
    string Apellido,
    string Nombre,
    string? Domicilio,
    int IdLocalidad,
    string Localidad,
    string? TelefonoFijo,
    string? TelefonoCelular,
    string? Facebook,
    string? Twitter);
