namespace ParcialProgramacion.Api.Models;

public class Localidad
{
    public int IdLocalidad { get; set; }
    public string LocalidadNombre { get; set; } = default!;
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
