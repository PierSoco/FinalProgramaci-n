namespace ParcialProgramacion.Api.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public string TipoDoc { get; set; } = default!;
    public string Documento { get; set; } = default!;
    public string Apellido { get; set; } = default!;
    public string Nombre { get; set; } = default!;
    public string? Domicilio { get; set; }
    public int IdLocalidad { get; set; }
    public Localidad? Localidad { get; set; }
    public string? TelefonoFijo { get; set; }
    public string? TelefonoCelular { get; set; }
    public string? Facebook { get; set; }
    public string? Twitter { get; set; }
    public ICollection<VentaDeServicio> Ventas { get; set; } = new List<VentaDeServicio>();
}
